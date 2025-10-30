using System;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;

namespace UserInformationSystem
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        protected int UserID => Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("Default.aspx");
            if (!IsPostBack) LoadData();
        }

        private void LoadData()
        {
            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT * FROM Users WHERE UserID=@id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", UserID);
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtFirst.Text = r["FirstName"].ToString();
                            txtLast.Text = r["LastName"].ToString();
                            string g = r["Gender"].ToString();
                            rMale.Checked = g == "Male";
                            rFemale.Checked = g == "Female";
                            txtBirth.Text = r["BirthDate"] != DBNull.Value ? Convert.ToDateTime(r["BirthDate"]).ToString("yyyy-MM-dd") : "";
                            txtEmail.Text = r["Email"].ToString();
                            txtPhone.Text = r["Phone"].ToString();
                            txtAddress.Text = r["Address"].ToString();
                            txtCity.Text = r["City"].ToString();
                            txtState.Text = r["State"].ToString();
                            txtPin.Text = r["Pincode"].ToString();
                        }
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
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
                string update;
                if (photoFileName != null)
                {
                    update = @"UPDATE Users SET FirstName=@fn,LastName=@ln,Gender=@g,Photo=@p,BirthDate=@b,Email=@e,Phone=@ph,Address=@ad,Pincode=@pin,City=@city,State=@state WHERE UserID=@id";
                }
                else
                {
                    update = @"UPDATE Users SET FirstName=@fn,LastName=@ln,Gender=@g,BirthDate=@b,Email=@e,Phone=@ph,Address=@ad,Pincode=@pin,City=@city,State=@state WHERE UserID=@id";
                }

                using (SqlCommand cmd = new SqlCommand(update, con))
                {
                    cmd.Parameters.AddWithValue("@fn", first);
                    cmd.Parameters.AddWithValue("@ln", last);
                    cmd.Parameters.AddWithValue("@g", gender);
                    if (photoFileName != null) cmd.Parameters.AddWithValue("@p", photoFileName);
                    cmd.Parameters.AddWithValue("@b", (object)birth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@ph", phone);
                    cmd.Parameters.AddWithValue("@ad", address);
                    cmd.Parameters.AddWithValue("@pin", pin);
                    cmd.Parameters.AddWithValue("@city", city);
                    cmd.Parameters.AddWithValue("@state", state);
                    cmd.Parameters.AddWithValue("@id", UserID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("Profile.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Profile.aspx");
        }
    }
}
