using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DietTracker
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblPageInfo.Text = "IsPostBack: " + IsPostBack;

            if (!IsPostBack)
            {
                lblWelcome.Text = "Welcome to Diet Tracker";

                ddlMeal.Items.Add("Breakfast");
                ddlMeal.Items.Add("Lunch");
                ddlMeal.Items.Add("Dinner");
                ddlMeal.Items.Add("Snacks");
            }
        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            lblWelcome.Text = "Selected Meal: " + ddlMeal.SelectedValue;
        }
    }
}