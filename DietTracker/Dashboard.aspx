<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="DietTracker.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
        <div>
            <h1>
                <asp:Label ID="lblWelcome" runat="server" />
            </h1>
            <p class="page-subtitle">
                <asp:Label ID="lblSelectedDate" runat="server" Text="Track your nutrition. Build healthier habits." />
            </p>
        </div>
    </div>

    <div class="date-card">
        <div class="date-field">
            <label for="<%= txtDate.ClientID %>">Select Date</label>
            <asp:TextBox ID="txtDate"
                runat="server"
                TextMode="Date"
                CssClass="date-input" />
        </div>

        <div class="action-group">
            <asp:Button ID="btnView"
                runat="server"
                Text="View Day"
                CssClass="primary-button"
                OnClick="btnView_Click" />

            <asp:Button ID="btnAddFood"
                runat="server"
                Text="Add Food"
                CssClass="secondary-button"
                OnClick="btnAddFood_Click" />
        </div>
    </div>

    <asp:Label ID="lblStatus" runat="server" CssClass="status-message" />

    <h2 class="section-title">Daily Nutrition Summary</h2>

    <div class="summary-grid">
        <div class="summary-card">
            <div class="summary-label">Total Calories</div>
            <div class="summary-value">
                <asp:Label ID="lblCalories" runat="server" Text="0" />
                <span class="summary-unit">kcal</span>
            </div>
        </div>

        <div class="summary-card">
            <div class="summary-label">Protein</div>
            <div class="summary-value">
                <asp:Label ID="lblProtein" runat="server" Text="0" />
                <span class="summary-unit">g</span>
            </div>
        </div>

        <div class="summary-card">
            <div class="summary-label">Carbohydrates</div>
            <div class="summary-value">
                <asp:Label ID="lblCarbs" runat="server" Text="0" />
                <span class="summary-unit">g</span>
            </div>
        </div>

        <div class="summary-card">
            <div class="summary-label">Fat</div>
            <div class="summary-value">
                <asp:Label ID="lblFat" runat="server" Text="0" />
                <span class="summary-unit">g</span>
            </div>
        </div>
    </div>

    <div class="card">
        <h2>Meal-wise Nutrition</h2>

        <div class="table-wrapper">
            <asp:GridView ID="gvMealTotals"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="data-table"
                GridLines="None"
                EmptyDataText="No food entries for this date."
                EmptyDataRowStyle-CssClass="empty-message">
                <Columns>
                    <asp:BoundField DataField="MealType" HeaderText="Meal" />
                    <asp:BoundField DataField="Calories" HeaderText="Calories (kcal)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Protein" HeaderText="Protein (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Carbs" HeaderText="Carbs (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Fat" HeaderText="Fat (g)" DataFormatString="{0:0.##}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="card">
        <h2>Food Entries</h2>

        <div class="table-wrapper">
            <asp:GridView ID="gvEntries"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="data-table"
                GridLines="None"
                EmptyDataText="No food entries yet."
                EmptyDataRowStyle-CssClass="empty-message">
                <Columns>
                    <asp:BoundField DataField="MealType" HeaderText="Meal" />
                    <asp:BoundField DataField="FoodName" HeaderText="Food Name" />
                    <asp:BoundField DataField="QuantityInGrams" HeaderText="Quantity (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Calories" HeaderText="Calories (kcal)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Protein" HeaderText="Protein (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Carbs" HeaderText="Carbs (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Fat" HeaderText="Fat (g)" DataFormatString="{0:0.##}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="daily-total">
        <h3>Your Daily Nutrition Total</h3>
        <asp:Label ID="lblDailyTotal" runat="server" />
    </div>

</asp:Content>
