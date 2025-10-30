<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="UserInformationSystem.Register" %>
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
                <h1>Register</h1>
            </div>
            <div class="nav">
                <a href="Default.aspx" class="button">Login</a>
            </div>
        </div>

        <div class="card">
            <h3>Create an account</h3>
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" CssClass="small"></asp:Label>

            <div class="form-grid" style="margin-top:12px">
                <div>
                    <label>First Name</label>
                    <asp:TextBox ID="txtFirst" runat="server"></asp:TextBox>
                </div>
                <div>
                    <label>Last Name</label>
                    <asp:TextBox ID="txtLast" runat="server"></asp:TextBox>
                </div>

                <div>
                    <label>Gender</label>
                    <div class="radio-group">
                        <asp:RadioButton ID="rMale" runat="server" GroupName="gender" Text="Male" Checked="true" />
                        <asp:RadioButton ID="rFemale" runat="server" GroupName="gender" Text="Female" />
                    </div>
                </div>
                <div>
                    <label>Birthdate</label>
                    <asp:TextBox ID="txtBirth" runat="server" TextMode="Date"></asp:TextBox>
                </div>

                <div>
                    <label>Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email"></asp:TextBox>
                </div>
                <div>
                    <label>Phone</label>
                    <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
                </div>

                <div class="full">
                    <label>Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2"></asp:TextBox>
                </div>

                <div>
                    <label>City</label>
                    <asp:TextBox ID="txtCity" runat="server"></asp:TextBox>
                </div>
                <div>
                    <label>State</label>
                    <asp:TextBox ID="txtState" runat="server"></asp:TextBox>
                </div>

                <div>
                    <label>Pincode</label>
                    <asp:TextBox ID="txtPin" runat="server"></asp:TextBox>
                </div>
                <div>
                    <label>Photo</label>
                    <asp:FileUpload ID="fuPhoto" runat="server" />
                </div>

                <div>
                    <label>Username</label>
                    <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
                </div>
                <div>
                    <label>Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
                </div>
            </div>

            <div style="margin-top:16px">
                <asp:Button ID="btnRegister" runat="server" CssClass="btn" Text="Register" OnClick="btnRegister_Click" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn ghost" Text="Cancel" OnClick="btnCancel_Click" />
            </div>
        </div>
    </form>
</body>
</html>
