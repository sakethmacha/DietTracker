using System.Collections.Generic;

namespace DietTracker
{
    public class FoodSearchItem
    {
        public string FdcId { get; set; }
        public string Description { get; set; }
        public decimal CaloriesPer100g { get; set; }
        public decimal ProteinPer100g { get; set; }
        public decimal CarbsPer100g { get; set; }
        public decimal FatPer100g { get; set; }
    }

    public class FoodSearchResponse
    {
        public List<FoodSearchItem> Foods { get; set; }
    }
}
