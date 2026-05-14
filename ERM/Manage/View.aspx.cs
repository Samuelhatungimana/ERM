using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERM.ERM.Manage
{
    public partial class View : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetDetails(Request.QueryString["id"]);
        }

        protected void GetDetails(string id)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
            string SQL = "SELECT * FROM Registrations WHERE RegistrationID='"+id+"';";
            using (SqlConnection connect= new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(SQL, connect);
                command.Connection = connect;
                command.Connection.Open();

                SqlDataReader reader = command.ExecuteReader();


                if (reader.HasRows)
                {

                    while (reader.Read())
                    {
                        lblFirstName.Text = reader["FirstName"].ToString();
                        lblLastName.Text = reader["LastName"].ToString();
                        lblEmail.Text = reader["EmailAddress"].ToString();

                        switch (reader["Rate"].ToString())
                        {
                            case "M":
                                lblRate.Text = "Member";
                                break;
                            case "N":
                                lblRate.Text = "Non-member";
                                break;
                            case "W":
                                lblRate.Text = "Dues Waiver Rate";
                                break;
                                 
             

                        }

                        lblLunch.Text = reader["Lunch"].ToString();

                        if (reader["Audio"].ToString() == "1")
                        {
                            lblAudio.Text = "Yes";

                        }
                        else
                        {
                            lblAudio.Text = "No";
                        }

                        if (reader["Visual"].ToString() == "1")
                        {
                            lblVisual.Text = "Yes";

                        }
                        else
                        {
                            lblVisual.Text = "No";
                        }

                        if (reader["Mobile"].ToString() == "1")
                        {
                            lblMobile.Text = "Yes";

                        }
                        else
                        {
                            lblMobile.Text = "No";
                        }

                    }
                }

                reader.Close();
                connect.Close();

            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("Edit.aspx?id="+Request.QueryString["id"]);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Response.Redirect("Delete.aspx?id="+Request.QueryString["id"]);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}