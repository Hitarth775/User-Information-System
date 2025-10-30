using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;

namespace UserInformationSystem
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = ""; txtPassword.Text = "";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMsg.Text = "Enter username and password.";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT UserID, PasswordHash, FirstName FROM Users WHERE Username=@u";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    con.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            string hash = r["PasswordHash"] as string;
                            if (HashHelper.VerifyHash(password, hash))
                            {
                                Session["UserID"] = r["UserID"];
                                Session["FirstName"] = r["FirstName"];
                                Response.Redirect("Profile.aspx");
                            }
                            else
                            {
                                lblMsg.Text = "Invalid credentials.";
                            }
                        }
                        else
                        {
                            lblMsg.Text = "Invalid credentials.";
                        }
                    }
                }
            }
        }
    }

    // small local helper for hashing (kept in same file, no App_Code)
    public static class HashHelper
    {
        public static string Hash(string input)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(input);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
        public static bool VerifyHash(string input, string hash)
        {
            if (string.IsNullOrEmpty(hash)) return false;
            return Hash(input) == hash;
        }
    }
}
