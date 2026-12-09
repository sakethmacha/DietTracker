using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace DietTracker
{
    public class NutritionApiService
    {
        private static readonly HttpClient Client = new HttpClient
        {
            BaseAddress = new Uri("https://api.nal.usda.gov/fdc/v1/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<List<FoodSearchItem>> SearchAsync(string query)
        {
            if (String.IsNullOrWhiteSpace(query))
                return new List<FoodSearchItem>();

            string key = ConfigurationManager.AppSettings["USDA_API_KEY"];
            if (String.IsNullOrWhiteSpace(key) || key.Contains("PASTE_YOUR"))
                throw new InvalidOperationException("Add your USDA API key to Web.config.");

            var body = new JObject
            {
                ["query"] = query.Trim(),
                ["pageSize"] = 20,
                ["dataType"] = new JArray("Foundation", "SR Legacy", "Survey (FNDDS)")
            };

            using (var request = new HttpRequestMessage(HttpMethod.Post, "foods/search?api_key=" + Uri.EscapeDataString(key))
            {
                Content = new StringContent(body.ToString(), Encoding.UTF8, "application/json")
            })
            using (var response = await Client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var json = JObject.Parse(await response.Content.ReadAsStringAsync());
                var results = new List<FoodSearchItem>();

                foreach (var food in json["foods"] ?? new JArray())
                {
                    var item = new FoodSearchItem
                    {
                        FdcId = (string)food["fdcId"],
                        Description = (string)food["description"] ?? "Unnamed food",
                        CaloriesPer100g = FindNutrient(food["foodNutrients"], 1008),
                        ProteinPer100g = FindNutrient(food["foodNutrients"], 1003),
                        CarbsPer100g = FindNutrient(food["foodNutrients"], 1005),
                        FatPer100g = FindNutrient(food["foodNutrients"], 1004)
                    };

                    // Ignore records without energy data.
                    if (!String.IsNullOrWhiteSpace(item.FdcId) && item.CaloriesPer100g >= 0)
                        results.Add(item);
                }
                return results;
            }
        }

        private static decimal FindNutrient(JToken nutrients, int nutrientId)
        {
            if (nutrients == null) return 0m;
            foreach (var n in nutrients)
            {
                int? id = (int?)n["nutrientId"] ?? (int?)n["nutrient"]?["id"];
                if (id == nutrientId)
                    return (decimal?)n["value"] ?? (decimal?)n["amount"] ?? 0m;
            }
            return 0m;
        }
    }
}
