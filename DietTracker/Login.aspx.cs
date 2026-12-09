using System;
using System.Web.UI;
using DiagTrace = System.Diagnostics.Trace;

namespace DietTracker
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["registered"] == "1")
            {
                lblMessage.CssClass = "message message-success";
                lblMessage.Text = "Account created successfully. Please sign in.";
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.CssClass = "message";

            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter your email and password.";
                return;
            }

            try
            {
                UserAuthRecord account = UserRepository.GetAuthRecordByEmail(email);

                if (account == null ||
                    !account.IsActive ||
                    string.IsNullOrEmpty(account.PasswordHash) ||
                    !PasswordUtil.Verify(password, account.PasswordHash))
                {
                    lblMessage.Text = "Invalid email or password.";
                    return;
                }

                Auth.SignIn(email);

                Response.Redirect("~/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                DiagTrace.TraceError("Login failed: {0}", ex);
                lblMessage.Text = "Unable to log in. Please try again.";
            }
        }
    }
}
