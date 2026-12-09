<%@ Page Title="Login" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DietTracker.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="auth-container">

        <div class="left-panel">
            <div class="logo">DietTracker</div>

            <h1>Welcome back!</h1>

            <p>
                Your health journey continues here.
                Log in to track your meals, monitor calories
                and stay on top of your nutrition goals.
            </p>

            <div class="features">
                &#10003; Track your daily calories<br />
                &#10003; Monitor protein, carbs and fats<br />
                &#10003; View your meal history<br />
                &#10003; Build healthier habits
            </div>
        </div>

        <div class="right-panel">

            <h2>Sign In</h2>

            <p class="subtitle">
                Enter your account details to continue.
            </p>

            <asp:Label ID="lblMessage" runat="server" CssClass="message" />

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
                    placeholder="Enter your password" />
            </div>

            <asp:Button ID="btnLogin" runat="server"
                Text="Login to Account"
                CssClass="auth-button"
                OnClick="btnLogin_Click" />

            <div class="auth-link">
                Don't have an account?
                <a href="Register.aspx">Create account</a>
            </div>

        </div>

    </div>

</asp:Content>
