using System;
using System.Data.SqlClient;
using System.Configuration;

namespace UserInformationSystem
{
    public partial class AddAchievement : System.Web.UI.Page
    {
        protected int UserID => Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
                Response.Redirect("Default.aspx");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string inst = txtInst.Text.Trim();
            string desc = txtDesc.Text.Trim();

            DateTime? dt = null;
            if (!string.IsNullOrEmpty(txtDate.Text))
            {
                DateTime d;
                if (DateTime.TryParse(txtDate.Text, out d))
                {
                    dt = d;
                }
            }

            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string ins = "INSERT INTO Achievements (UserID, Title, Description, Institution, DateObtained) VALUES (@uid,@t,@d,@i,@date)";
                using (SqlCommand cmd = new SqlCommand(ins, con))
                {
                    cmd.Parameters.AddWithValue("@uid", UserID);
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@d", desc);
                    cmd.Parameters.AddWithValue("@i", inst);
                    cmd.Parameters.AddWithValue("@date", (object)dt ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("ViewAchievements.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Profile.aspx");
        }
    }
}
