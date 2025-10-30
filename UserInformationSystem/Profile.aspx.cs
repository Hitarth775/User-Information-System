using System;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace UserInformationSystem
{
    public partial class Profile : System.Web.UI.Page
    {
        protected int UserID => Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack) LoadProfile();
        }

        private void LoadProfile()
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
                            string photo = r["Photo"] as string;
                            imgPhoto.ImageUrl = !string.IsNullOrEmpty(photo) ? ("~/Images/" + photo) : "~/Images/default.png";
                            lblName.Text = $"{r["FirstName"]} {r["LastName"]}";
                            lblUsername.Text = r["Username"].ToString();
                            lblEmail.Text = r["Email"].ToString();
                            lblPhone.Text = r["Phone"].ToString();

                            lblFullName.Text = lblName.Text;
                            lblGender.Text = r["Gender"].ToString();
                            lblBirth.Text = r["BirthDate"] != DBNull.Value ? Convert.ToDateTime(r["BirthDate"]).ToString("yyyy-MM-dd") : "";
                            lblAddress.Text = r["Address"].ToString();
                            lblCityState.Text = $"{r["City"]}, {r["State"]}, {r["Pincode"]}";
                        }
                    }
                }
            }
        }

        protected void lnkLogout_ServerClick(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Default.aspx");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // delete account (and image)
            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                // fetch photo
                string getPhoto = "SELECT Photo FROM Users WHERE UserID=@id";
                using (SqlCommand c1 = new SqlCommand(getPhoto, con))
                {
                    c1.Parameters.AddWithValue("@id", UserID);
                    con.Open();
                    var photo = c1.ExecuteScalar() as string;
                    con.Close();

                    string del = "DELETE FROM Users WHERE UserID=@id";
                    using (SqlCommand c2 = new SqlCommand(del, con))
                    {
                        c2.Parameters.AddWithValue("@id", UserID);
                        con.Open();
                        c2.ExecuteNonQuery();
                        con.Close();
                    }

                    if (!string.IsNullOrEmpty(photo))
                    {
                        string path = Server.MapPath("~/Images/" + photo);
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    }

                    Session.Clear();
                    Response.Redirect("Default.aspx");
                }
            }
        }
    }
}
