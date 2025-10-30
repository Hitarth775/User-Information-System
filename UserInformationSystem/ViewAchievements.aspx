<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewAchievements.aspx.cs" Inherits="UserInformationSystem.ViewAchievements" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>User Information System</title>
    <link rel="stylesheet" href="Styles/style.css" />
</head>
<body>
    <form runat="server" class="container">
        <div class="header">
            <div class="brand">
                <div class="logo">ACH</div>
                <h1>My Achievements</h1>
            </div>
            <div class="nav">
                <a href="Profile.aspx" class="button">Profile</a>
            </div>
        </div>

        <div class="card">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>

            <asp:GridView ID="gvAchievements" runat="server" AutoGenerateColumns="False" CssClass="table">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="Institution" HeaderText="Institution" />
                    <asp:BoundField DataField="DateObtained" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <a href='<%# "UpdateAchievement.aspx?id=" + Eval("AchievementID") %>'>Edit</a> |
                            <asp:LinkButton ID="lnkDel" runat="server" CommandArgument='<%# Eval("AchievementID") %>' OnCommand="lnkDel_Command">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div style="margin-top:12px">
                <a href="AddAchievement.aspx" class="btn">Add New</a>
            </div>
        </div>
    </form>
</body>
</html>
