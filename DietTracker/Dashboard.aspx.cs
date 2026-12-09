using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using DiagTrace = System.Diagnostics.Trace;

namespace DietTracker
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Auth.EnsureAuthenticated())
                return;

            if (!IsPostBack)
            {
                DateTime initialDate = ParseQueryDate(Request.QueryString["date"]);
                txtDate.Text = initialDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                LoadDashboard();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        protected void btnAddFood_Click(object sender, EventArgs e)
        {
            DateTime selectedDate;
            if (!TryGetSelectedDate(out selectedDate))
                selectedDate = DateTime.Today;

            Response.Redirect("~/SearchFood.aspx?date=" + selectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadDashboard()
        {
            lblStatus.Text = string.Empty;
            lblStatus.CssClass = "status-message";

            DateTime date;
            if (!TryGetSelectedDate(out date))
            {
                lblStatus.Text = "Please select a valid date.";
                lblStatus.CssClass = "status-message status-error";
                return;
            }

            if (Master is SiteMaster siteMaster)
                siteMaster.SetSelectedDate(date);

            lblSelectedDate.Text = "Nutrition overview for " + date.ToString("dddd, MMM d, yyyy", CultureInfo.InvariantCulture) + ".";

            try
            {
                int userId = Auth.CurrentUserId;

                string userName = UserRepository.GetUserNameById(userId);
                lblWelcome.Text = string.IsNullOrWhiteSpace(userName)
                    ? "Welcome"
                    : "Welcome, " + Server.HtmlEncode(userName);

                DataTable totals = DashboardRepository.GetMealTotals(userId, date);
                DataTable entries = DashboardRepository.GetDailyEntries(userId, date);

                gvMealTotals.DataSource = totals;
                gvMealTotals.DataBind();

                gvEntries.DataSource = entries;
                gvEntries.DataBind();

                decimal calories = 0m;
                decimal protein = 0m;
                decimal carbs = 0m;
                decimal fat = 0m;

                foreach (DataRow row in totals.Rows)
                {
                    calories += row["Calories"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Calories"]);
                    protein += row["Protein"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Protein"]);
                    carbs += row["Carbs"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Carbs"]);
                    fat += row["Fat"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Fat"]);
                }

                lblCalories.Text = calories.ToString("0.##", CultureInfo.InvariantCulture);
                lblProtein.Text = protein.ToString("0.##", CultureInfo.InvariantCulture);
                lblCarbs.Text = carbs.ToString("0.##", CultureInfo.InvariantCulture);
                lblFat.Text = fat.ToString("0.##", CultureInfo.InvariantCulture);

                lblDailyTotal.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "<span>{0:0.##} kcal</span><br />" +
                    "Protein: {1:0.##} g &nbsp; | &nbsp; " +
                    "Carbs: {2:0.##} g &nbsp; | &nbsp; " +
                    "Fat: {3:0.##} g",
                    calories,
                    protein,
                    carbs,
                    fat);
            }
            catch (Exception ex)
            {
                DiagTrace.TraceError("Failed to load dashboard: {0}", ex);
                lblStatus.Text = "Unable to load nutrition data right now. Please try again.";
                lblStatus.CssClass = "status-message status-error";
            }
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
