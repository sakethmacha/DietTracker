using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using DiagTrace = System.Diagnostics.Trace;

namespace DietTracker
{
    public partial class Register : Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (name.Length == 0 ||
                name.Length > 100 ||
                email.Length > 256 ||
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ||
                password.Length < 10)
            {
                lblMessage.Text = "Enter a valid name, email and password with at least 10 characters.";
                return;
            }

            try
            {
                string passwordHash = PasswordUtil.Hash(password);
                if (!UserRepository.CreateUser(name, email, passwordHash))
                {
                    lblMessage.Text = "Account could not be created.";
                    return;
                }

                Response.Redirect("~/Login.aspx?registered=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    lblMessage.Text = "An account with this email already exists.";
                }
                else
                {
                    DiagTrace.TraceError("Registration database error: {0}", ex);
                    lblMessage.Text = "Unable to create your account right now. Please try again.";
                }
            }
            catch (Exception ex)
            {
                DiagTrace.TraceError("Registration failed: {0}", ex);
                lblMessage.Text = "Unable to create your account right now. Please try again.";
            }
        }
    }
}
