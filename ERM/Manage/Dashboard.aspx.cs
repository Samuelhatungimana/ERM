using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERM.ERM.Manage
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayGrid();
            }

         
        }

        protected void DisplayGrid()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
                string SQL = "SELECT RegistrationID, FirstName+' ' +LastName AS Name,EmailAddress, CONVERT(varchar,DateTimeCreated,1) AS DateTimeCreated FROM Registrations WHERE isDeleted=0";
                using (SqlConnection connect= new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(SQL, connect);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataSet data = new DataSet();
                    adapter.Fill(data,"Registrations");
                    RegistrationGrid.DataSource = data;
                    RegistrationGrid.DataBind();


                    if (data.Tables[0].Rows.Count==0)
                    {
                        lblNoRecords.Visible = true;

                    }
                    else
                    {
                        lblNoRecords.Visible = false;

                    }

                }

            }
            catch
            {
                lblNoRecords.Visible = false;

            }
        }

        protected void RegistrationGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            RegistrationGrid.PageIndex = e.NewPageIndex;
            DisplayGrid();
        }

        protected void cmdHash_Click(object sender, EventArgs e)
        {

        }
    }
}