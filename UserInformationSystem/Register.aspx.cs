using System;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;

namespace UserInformationSystem
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string first = txtFirst.Text.Trim();
            string last = txtLast.Text.Trim();
            string gender = rMale.Checked ? "Male" : "Female";
            DateTime? birth = null;
            if (!string.IsNullOrEmpty(txtBirth.Text))
            {
                DateTime dt;
                if (DateTime.TryParse(txtBirth.Text, out dt))
                    birth = dt;
                else
                    birth = null;
            }
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string city = txtCity.Text.Trim();
            string state = txtState.Text.Trim();
            string pin = txtPin.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMsg.Text = "Username and password required.";
                return;
            }

            string photoFileName = null;
            if (fuPhoto.HasFile)
            {
                string ext = Path.GetExtension(fuPhoto.FileName);
                string allowed = ".jpg,.jpeg,.png,.gif";
                if (!allowed.Contains(ext.ToLower()))
                {
                    lblMsg.Text = "Invalid photo format.";
                    return;
                }
                string folder = Server.MapPath("~/Images");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                photoFileName = Guid.NewGuid().ToString("N") + ext;
                fuPhoto.SaveAs(Path.Combine(folder, photoFileName));
            }

            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string insert = @"INSERT INTO Users
                (FirstName, LastName, Gender, Photo, BirthDate, Email, Phone, Address, Pincode, City, State, Username, PasswordHash)
                VALUES (@fn,@ln,@g,@p,@b,@e,@ph,@ad,@pin,@city,@state,@u,@pw)";
                using (SqlCommand cmd = new SqlCommand(insert, con))
                {
                    cmd.Parameters.AddWithValue("@fn", first);
                    cmd.Parameters.AddWithValue("@ln", last);
                    cmd.Parameters.AddWithValue("@g", gender);
                    cmd.Parameters.AddWithValue("@p", (object)photoFileName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@b", (object)birth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@ph", phone);
                    cmd.Parameters.AddWithValue("@ad", address);
                    cmd.Parameters.AddWithValue("@pin", pin);
                    cmd.Parameters.AddWithValue("@city", city);
                    cmd.Parameters.AddWithValue("@state", state);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@pw", HashHelper.Hash(password));

                    con.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                        Response.Redirect("Default.aspx");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627) // unique constraint
                            lblMsg.Text = "Username already exists.";
                        else
                            lblMsg.Text = "Error: " + ex.Message;
                    }
                }
            }
        }
    }
}
