using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERM.ERM
{
    public partial class Registration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected bool VerifyForm()
        {
            if (txtFirstName.Text==string.Empty)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your first Name!";
                txtFirstName.Focus();
                return false;
            }
            else if(txtLastName.Text==string.Empty)
            {

                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your last Name!";
                txtLastName.Focus();
                return false;
                
            }
            else if (txtEmail.Text==string.Empty)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your Email!";
                txtEmail.Focus();
                return false;


            }
            else if (txtConfirmEmail.Text!=txtEmail.Text)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please Confirm your Email!";

                txtConfirmEmail.Text = string.Empty;
                txtEmail.Focus();
                return false;

            }
            else if (lstRate.SelectedValue=="NULL")
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please select a rate";
                lstRate.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        // connecting to the database
        protected bool AddRegistration()
        {
            
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
                string SQL = "INSERT INTO Registrations(RegistrationID,FirstName,LastName,EmailAddress,Rate,Lunch,Audio,Visual,Mobile,DateTimeCreated) VALUES(@RegistrationId,@FirstName,@LastName,@EmailAddress,@Rate,@Lunch,@Audio,@Visual,@Mobile,@DateTimeCreated)";
                using(SqlConnection connect= new SqlConnection( connectionString))
                {

                    SqlCommand command = new SqlCommand(SQL, connect);

                    command.Parameters.AddWithValue("@RegistrationID", Guid.NewGuid().ToString());
                    command.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    command.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    command.Parameters.AddWithValue("@EmailAddress", txtEmail.Text);
                    command.Parameters.AddWithValue("@Rate", lstRate.SelectedValue);

                    if (optRegular.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Regular");
                        
                    }
                    else if (optKosher.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Kosher");

                    }
                    else if (optVegeterian.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Vegetarian");
                    }
                    else if (optVegan.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Vegan");
                    }
                    else if (optFruit.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Fruit");
                    }
                    else if (optGlutenFree.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Gluten Free");
                    }
                    else if (optLactoseFree.Checked == true)
                    {
                        command.Parameters.AddWithValue("@Lunch", "Lactose Free");
                    }

                    command.Parameters.AddWithValue("@Audio", chkAudio.Checked);
                    command.Parameters.AddWithValue("@Visual", chkVisual.Checked);
                    command.Parameters.AddWithValue("@Mobile", chkMobile.Checked);
                    command.Parameters.AddWithValue("@DateTimeCreated", DateTime.Now);

                    connect.Open();
                    command.ExecuteNonQuery();

                }

                return true;
            
            
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            if (VerifyForm() ==true)
            {
                if (AddRegistration()==true)
                {
                    Response.Redirect("ThankYou.aspx");

                }
                else
                {
                    Response.Redirect("Error.aspx");
                }
               
            }

            
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("http://www.soa.org");
        }
    }
}