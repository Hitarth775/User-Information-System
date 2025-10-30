<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="UserInformationSystem.Default" %>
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
                <h1>User Information System</h1>
            </div>
            <div class="nav">
                <a runat="server" id="lnkRegister" href="Register.aspx" class="button">Register</a>
            </div>
        </div>

        <div class="card" style="max-width:720px;margin:auto">
            <h2 style="margin-top:0">Sign in</h2>
            <p class="small">Enter your username and password to access your profile.</p>

            <asp:Label ID="lblMsg" runat="server" CssClass="small" ForeColor="Red"></asp:Label>

            <div style="margin-top:16px">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
            </div>
            <div style="margin-top:12px">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
            </div>

            <div style="margin-top:16px;display:flex;gap:12px">
                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn ghost" OnClick="btnClear_Click" />
            </div>
        </div>
    </form>
</body>
</html>
