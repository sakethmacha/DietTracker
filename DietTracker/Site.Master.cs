using System;
using System.Globalization;
using System.Web.UI;

namespace DietTracker
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UpdateActiveNavigation();
        }

        public void SetSelectedDate(DateTime date)
        {
            string formattedDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string encodedDate = Server.UrlEncode(formattedDate);

            lnkBrand.HRef = "~/Dashboard.aspx?date=" + encodedDate;
            lnkDashboard.HRef = "~/Dashboard.aspx?date=" + encodedDate;
            lnkAddFood.HRef = "~/SearchFood.aspx?date=" + encodedDate;
        }

        private void UpdateActiveNavigation()
        {
            string path = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;

            if (path.IndexOf("Dashboard", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lnkDashboard.Attributes["class"] = "nav-link active";
                lnkAddFood.Attributes["class"] = "nav-link";
            }
            else if (path.IndexOf("SearchFood", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lnkDashboard.Attributes["class"] = "nav-link";
                lnkAddFood.Attributes["class"] = "nav-link active";
            }
            else
            {
                lnkDashboard.Attributes["class"] = "nav-link";
                lnkAddFood.Attributes["class"] = "nav-link";
            }
        }
    }
}