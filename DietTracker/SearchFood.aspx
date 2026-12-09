<%@ Page Title="Search Food" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="SearchFood.aspx.cs" Inherits="DietTracker.SearchFood" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
        <div>
            <h1>Search &amp; Add Food</h1>
            <p class="page-subtitle">Find your food, enter the quantity in grams, and log it to your meal.</p>
        </div>

        <asp:HyperLink ID="hlBackToDashboard"
            runat="server"
            NavigateUrl="~/Dashboard.aspx"
            CssClass="secondary-button"
            Text="Back to Dashboard" />
    </div>

    <div class="card">
        <h2>Meal Details</h2>

        <div class="form-grid">
            <div class="field">
                <label for="<%= txtDate.ClientID %>">Select Date</label>
                <asp:TextBox ID="txtDate"
                    runat="server"
                    TextMode="Date"
                    CssClass="input-control" />
            </div>

            <div class="field">
                <label for="<%= ddlMeal.ClientID %>">Select Meal</label>
                <asp:DropDownList ID="ddlMeal"
                    runat="server"
                    CssClass="input-control">
                    <asp:ListItem>Breakfast</asp:ListItem>
                    <asp:ListItem>Lunch</asp:ListItem>
                    <asp:ListItem>Snacks</asp:ListItem>
                    <asp:ListItem>Dinner</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <h2 style="margin-top: 24px;">Find Your Food</h2>

        <div class="search-area">
            <asp:TextBox ID="txtSearch"
                runat="server"
                CssClass="search-box"
                MaxLength="150"
                placeholder="Example: Chicken breast, rice, egg, banana..." />

            <asp:Button ID="btnSearch"
                runat="server"
                Text="Search Food"
                CssClass="primary-button"
                OnClick="btnSearch_Click" />
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="status-message" />
    </div>

    <div class="card">
        <div class="results-heading">
            <h2>Food Search Results</h2>
            <span class="info-text">Nutrition values per 100g</span>
        </div>

        <div class="table-wrapper">
            <asp:GridView ID="gvFoods"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="food-grid"
                DataKeyNames="FdcId,Description,CaloriesPer100g,ProteinPer100g,CarbsPer100g,FatPer100g"
                OnRowCommand="gvFoods_RowCommand"
                EmptyDataText="No foods found. Search for a food to get started."
                EmptyDataRowStyle-CssClass="empty-message"
                GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Description" HeaderText="Food Name" />
                    <asp:BoundField DataField="CaloriesPer100g" HeaderText="Calories (kcal)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="ProteinPer100g" HeaderText="Protein (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="CarbsPer100g" HeaderText="Carbs (g)" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="FatPer100g" HeaderText="Fat (g)" DataFormatString="{0:0.##}" />

                    <asp:TemplateField HeaderText="Quantity (g)">
                        <ItemTemplate>
                            <asp:TextBox ID="txtGrams"
                                runat="server"
                                Text="100"
                                inputmode="decimal"
                                CssClass="grams-input" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:Button ID="btnAdd"
                                runat="server"
                                Text="Add Food"
                                CssClass="add-button"
                                CommandName="AddFood"
                                CommandArgument="<%# Container.DataItemIndex %>"
                                OnClientClick="return preventDoubleAdd(this);" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <script type="text/javascript">
        function preventDoubleAdd(button) {
            if (!button) return true;
            if (button.dataset.submitted === '1') {
                return false;
            }
            button.dataset.submitted = '1';
            setTimeout(function () {
                button.disabled = true;
                button.value = 'Adding...';
            }, 0);
            return true;
        }
    </script>

</asp:Content>
