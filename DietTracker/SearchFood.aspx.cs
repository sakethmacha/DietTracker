using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using DiagTrace = System.Diagnostics.Trace;

namespace DietTracker
{
    public partial class SearchFood : Page
    {
        private const string ViewStateTokenKey = "SearchActionToken";
        private const string SessionTokensKey = "ActiveSearchActionTokens";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Auth.EnsureAuthenticated())
                return;

            if (!IsPostBack)
            {
                DateTime initialDate = ParseQueryDate(Request.QueryString["date"]);
                txtDate.Text = initialDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                string mealParam = Request.QueryString["meal"];
                if (FoodRepository.IsValidMealType(mealParam))
                {
                    ListItem item = ddlMeal.Items.FindByValue(mealParam.Trim());
                    if (item != null)
                        ddlMeal.SelectedValue = item.Value;
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            DateTime selectedDate;
            if (!TryGetSelectedDate(out selectedDate))
                selectedDate = DateTime.Today;

            string dashboardUrl = "~/Dashboard.aspx?date=" + selectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            hlBackToDashboard.NavigateUrl = dashboardUrl;

            if (Master is SiteMaster siteMaster)
                siteMaster.SetSelectedDate(selectedDate);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                SetMessage("Enter a food name to search.", "status-error");
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(ExecuteFoodSearchAsync));
        }

        private async Task ExecuteFoodSearchAsync()
        {
            try
            {
                var service = new NutritionApiService();
                List<FoodSearchItem> foods = await service.SearchAsync(txtSearch.Text.Trim());

                gvFoods.DataSource = foods;
                gvFoods.DataBind();

                IssueSearchActionToken();

                if (foods.Count == 0)
                {
                    SetMessage("No matching foods were found. Try a simpler or different search term.", "status-info");
                }
                else
                {
                    SetMessage(
                        foods.Count + " result(s) found. Values are shown per 100g; verify the food description before adding.",
                        "status-info");
                }
            }
            catch (Exception ex)
            {
                DiagTrace.TraceError("Food search failed: {0}", ex);
                SetMessage("Food search failed. Please verify the USDA API configuration and internet connection.", "status-error");
            }
        }

        protected void gvFoods_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "AddFood")
                return;

            int rowIndex;
            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), out rowIndex) ||
                rowIndex < 0 ||
                rowIndex >= gvFoods.Rows.Count ||
                rowIndex >= gvFoods.DataKeys.Count)
            {
                SetMessage("Invalid food selection. Please search again.", "status-error");
                return;
            }

            GridViewRow row = gvFoods.Rows[rowIndex];
            var gramsBox = row.FindControl("txtGrams") as TextBox;

            decimal grams;
            if (gramsBox == null ||
                !decimal.TryParse(gramsBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out grams) ||
                grams <= 0m ||
                grams > 5000m)
            {
                SetMessage("Enter a valid quantity between 0.01 and 5000 grams.", "status-error");
                return;
            }

            DateTime selectedDate;
            if (!TryGetSelectedDate(out selectedDate))
            {
                SetMessage("Select a valid date.", "status-error");
                return;
            }

            string selectedMeal = ddlMeal.SelectedValue;
            if (!FoodRepository.IsValidMealType(selectedMeal))
            {
                SetMessage("Select a valid meal.", "status-error");
                return;
            }

            if (!ConsumeSearchActionToken())
            {
                ClearSearchResults();
                SetMessage("This food entry was already submitted. Search again to add another food.", "status-info");
                return;
            }

            DataKey keys = gvFoods.DataKeys[rowIndex];
            var food = new FoodSearchItem
            {
                FdcId = Convert.ToString(keys["FdcId"], CultureInfo.InvariantCulture),
                Description = Convert.ToString(keys["Description"], CultureInfo.InvariantCulture),
                CaloriesPer100g = Convert.ToDecimal(keys["CaloriesPer100g"], CultureInfo.InvariantCulture),
                ProteinPer100g = Convert.ToDecimal(keys["ProteinPer100g"], CultureInfo.InvariantCulture),
                CarbsPer100g = Convert.ToDecimal(keys["CarbsPer100g"], CultureInfo.InvariantCulture),
                FatPer100g = Convert.ToDecimal(keys["FatPer100g"], CultureInfo.InvariantCulture)
            };

            try
            {
                FoodRepository.AddFoodEntry(Auth.CurrentUserId, selectedDate, selectedMeal, food, grams);

                ClearSearchResults();
                txtSearch.Text = string.Empty;

                SetMessage(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "Added {0} ({1:0.##} g) to {2} for {3:yyyy-MM-dd}. You can search for another food or change the meal above.",
                        Server.HtmlEncode(food.Description),
                        grams,
                        Server.HtmlEncode(selectedMeal),
                        selectedDate),
                    "status-success");
            }
            catch (Exception ex)
            {
                DiagTrace.TraceError("Failed to save food entry: {0}", ex);
                SetMessage("Could not save this food. Please try again.", "status-error");
            }
        }

        private void ClearSearchResults()
        {
            gvFoods.DataSource = null;
            gvFoods.DataBind();
            ViewState.Remove(ViewStateTokenKey);
        }

        private void IssueSearchActionToken()
        {
            string token = Guid.NewGuid().ToString("N");
            ViewState[ViewStateTokenKey] = token;

            if (Session == null)
                return;

            var tokens = Session[SessionTokensKey] as HashSet<string>;
            if (tokens == null)
            {
                tokens = new HashSet<string>(StringComparer.Ordinal);
                Session[SessionTokensKey] = tokens;
            }

            if (tokens.Count >= 20)
                tokens.Clear();

            tokens.Add(token);
        }

        private bool ConsumeSearchActionToken()
        {
            string token = ViewState[ViewStateTokenKey] as string;
            if (string.IsNullOrEmpty(token))
                return false;

            ViewState.Remove(ViewStateTokenKey);

            if (Session == null)
                return true;

            var tokens = Session[SessionTokensKey] as HashSet<string>;
            return tokens != null && tokens.Remove(token);
        }

        private void SetMessage(string htmlMessage, string statusCssClass)
        {
            lblMessage.Text = htmlMessage;
            lblMessage.CssClass = "status-message " + statusCssClass;
        }

        private bool TryGetSelectedDate(out DateTime date)
        {
            return DateTime.TryParseExact(
                txtDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        private static DateTime ParseQueryDate(string rawDate)
        {
            if (DateTime.TryParseExact(rawDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime exactDate))
                return exactDate;

            if (DateTime.TryParse(rawDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                return parsedDate.Date;

            return DateTime.Today;
        }
    }
}
