<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateAchievement.aspx.cs" Inherits="UserInformationSystem.UpdateAchievement" %>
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
                <div class="logo">EDIT</div>
                <h1>Edit Achievement</h1>
            </div>
            <div class="nav">
                <a href="ViewAchievements.aspx" class="button">Back</a>
            </div>
        </div>

        <div class="card">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>

            <div style="max-width:720px">
                <label>Title</label>
                <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>

                <label style="margin-top:8px">Institution</label>
                <asp:TextBox ID="txtInst" runat="server"></asp:TextBox>

                <label style="margin-top:8px">Description</label>
                <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" Rows="4"></asp:TextBox>

                <label style="margin-top:8px">Date Obtained</label>
                <asp:TextBox ID="txtDate" runat="server" TextMode="Date"></asp:TextBox>

                <div style="margin-top:12px">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn" Text="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn ghost" Text="Cancel" OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
