<%@ Page Title="Create Account" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="DietTracker.Register" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="auth-container">

        <div class="left-panel">
            <div class="logo">DietTracker</div>

            <h1>Build healthier habits, one meal at a time.</h1>

            <p>
                Track your daily food intake, calculate calories
                and understand your nutrition with ease.
            </p>

            <div class="features">
                &#10003; Track breakfast, lunch, snacks and dinner<br />
                &#10003; Calculate calories based on food weight<br />
                &#10003; Monitor your daily nutrition<br />
                &#10003; Stay consistent with your goals
            </div>
        </div>

        <div class="right-panel">

            <h2>Create Account</h2>

            <p class="subtitle">
                Start your healthy journey today.
            </p>

            <asp:Label ID="lblMessage" runat="server" CssClass="message" />

            <div class="field">
                <label for="<%= txtName.ClientID %>">Your Name</label>
                <asp:TextBox ID="txtName" runat="server"
                    CssClass="input-box"
                    MaxLength="100"
                    placeholder="Enter your full name" />
            </div>

            <div class="field">
                <label for="<%= txtEmail.ClientID %>">Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="input-box"
                    TextMode="Email"
                    MaxLength="256"
                    placeholder="Enter your email" />
            </div>

            <div class="field">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server"
                    CssClass="input-box"
                    TextMode="Password"
                    placeholder="Minimum 10 characters" />
            </div>

            <asp:Button ID="btnRegister" runat="server"
                Text="Create Account"
                CssClass="auth-button"
                OnClick="btnRegister_Click" />

            <div class="auth-link">
                Already have an account?
                <a href="Login.aspx">Sign in</a>
            </div>

        </div>

    </div>

</asp:Content>
