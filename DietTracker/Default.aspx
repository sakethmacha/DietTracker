<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DietTracker._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
       <h2>Diet & Calorie Tracker</h2>

        <asp:Label
            ID="lblWelcome"
            runat="server">
        </asp:Label>

        <br /><br />

        <asp:DropDownList
            ID="ddlMeal"
            runat="server">
        </asp:DropDownList>

        <br /><br />

        <asp:Button
            ID="btnClick"
            runat="server"
            Text="Click Me"
            OnClick="btnClick_Click" />

        <br /><br />

        <asp:Label
            ID="lblPageInfo"
            runat="server">
        </asp:Label>
    </main>

</asp:Content>
