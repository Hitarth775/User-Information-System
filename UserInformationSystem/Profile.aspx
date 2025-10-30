<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="UserInformationSystem.Profile" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>User Information System</title>
    <link rel="stylesheet" href="Styles/style.css" />
</head>
<body>
    <form id="form1" runat="server" class="container">
        <div class="header">
            <div class="brand">
                <div class="logo">UI</div>
                <h1>My Profile</h1>
            </div>
            <div class="nav">
                <a href="AddAchievement.aspx" class="small">Add Achievement</a>
                <a href="ViewAchievements.aspx" class="small" style="margin-left:8px">My Achievements</a>
                <a runat="server" id="lnkLogout" href="Default.aspx" class="button" style="margin-left:12px" OnServerClick="lnkLogout_ServerClick">Logout</a>
            </div>
        </div>

        <div class="card">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" CssClass="small"></asp:Label>

            <div id="profileArea" runat="server">
                <div class="profile-row">
                    <asp:Image ID="imgPhoto" runat="server" CssClass="" ImageUrl="Images/default.png" />
                    <div style="flex:1">
                        <h2><asp:Label ID="lblName" runat="server" Text="Name"></asp:Label></h2>
                        <p class="small">Username: <asp:Label ID="lblUsername" runat="server"></asp:Label></p>
                        <p class="small">Email: <asp:Label ID="lblEmail" runat="server"></asp:Label></p>
                        <p class="small">Phone: <asp:Label ID="lblPhone" runat="server"></asp:Label></p>

                        <div style="margin-top:12px">
                            <a runat="server" id="lnkEdit" href="UpdateProfile.aspx" class="btn ghost">Edit Profile</a>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete Account" CssClass="btn red" OnClick="btnDelete_Click" />
                        </div>
                    </div>
                </div>

                <hr style="margin:16px 0" />
                <h3>Details</h3>
                <table class="table">
                    <tr><th>Full Name</th><td><asp:Label ID="lblFullName" runat="server"></asp:Label></td></tr>
                    <tr><th>Gender</th><td><asp:Label ID="lblGender" runat="server"></asp:Label></td></tr>
                    <tr><th>Birthdate</th><td><asp:Label ID="lblBirth" runat="server"></asp:Label></td></tr>
                    <tr><th>Address</th><td><asp:Label ID="lblAddress" runat="server"></asp:Label></td></tr>
                    <tr><th>City, State, Pincode</th><td><asp:Label ID="lblCityState" runat="server"></asp:Label></td></tr>
                </table>
            </div>
        </div>
    </form>
</body>
</html>
