using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace UserInformationSystem
{
    public partial class ViewAchievements : System.Web.UI.Page
    {
        protected int UserID => Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("Default.aspx");
            if (!IsPostBack) LoadGrid();
        }

        private void LoadGrid()
        {
            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT AchievementID, Title, Institution, DateObtained FROM Achievements WHERE UserID=@uid ORDER BY DateObtained DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@uid", UserID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvAchievements.DataSource = dt;
                    gvAchievements.DataBind();
                }
            }
        }

        protected void lnkDel_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string cs = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string del = "DELETE FROM Achievements WHERE AchievementID=@id AND UserID=@uid";
                using (SqlCommand cmd = new SqlCommand(del, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@uid", UserID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadGrid();
        }
    }
}
