using System;
using System.Data.SqlClient;
using System.Configuration;

namespace UserInformationSystem
{
    public partial class UpdateAchievement : System.Web.UI.Page
    {
        protected int UserID => Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : -1;
        protected int AchievementID => Request.QueryString["id"] != null ? Convert.ToInt32(Request.QueryString["id"]) : -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("Default.aspx");
            if (!IsPostBack) LoadAchievement();
        }

        private void LoadAchievement()
        {
            if (AchievementID <= 0) { Response.Redirect("ViewAchievements.aspx"); return; }
            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT * FROM Achievements WHERE AchievementID=@id AND UserID=@uid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", AchievementID);
                    cmd.Parameters.AddWithValue("@uid", UserID);
                    con.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtTitle.Text = r["Title"].ToString();
                            txtInst.Text = r["Institution"].ToString();
                            txtDesc.Text = r["Description"].ToString();
                            txtDate.Text = r["DateObtained"] != DBNull.Value ? Convert.ToDateTime(r["DateObtained"]).ToString("yyyy-MM-dd") : "";
                        }
                        else
                        {
                            Response.Redirect("ViewAchievements.aspx");
                        }
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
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
                string upd = "UPDATE Achievements SET Title=@t, Institution=@i, Description=@d, DateObtained=@date WHERE AchievementID=@id AND UserID=@uid";
                using (SqlCommand cmd = new SqlCommand(upd, con))
                {
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@i", inst);
                    cmd.Parameters.AddWithValue("@d", desc);
                    cmd.Parameters.AddWithValue("@date", (object)dt ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", AchievementID);
                    cmd.Parameters.AddWithValue("@uid", UserID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            Response.Redirect("ViewAchievements.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewAchievements.aspx");
        }
    }
}
