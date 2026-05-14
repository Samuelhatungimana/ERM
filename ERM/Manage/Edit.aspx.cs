using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERM.ERM.Manage
{
    public partial class Edit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)

        {

            if (!IsPostBack)
            {
                GetDetails(Request.QueryString["id"]);
            }

        }

        protected void GetDetails(string id)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
            string SQL = "SELECT * FROM Registrations WHERE RegistrationID=' " + id + " '";
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(SQL, connect);
                command.Connection = connect;
                command.Connection.Open();

                SqlDataReader reader = command.ExecuteReader();


                if (reader.HasRows)
                {

                    while (reader.Read())
                    {
                        txtFirstName.Text = reader["FirstName"].ToString();
                        txtFirstName.Text = reader["LastName"].ToString();
                        txtFirstName.Text = reader["Email"].ToString();

                        lstRate.SelectedValue = reader["Lunch"].ToString();

                       

                        switch (reader["Lunch"].ToString())
                        {
                            case "Regular":
                                optRegular.Checked = true;
                                break;
                            case "Kosher":
                                optKosher.Checked = true;
                                break;

                            case "Vegeterian":
                                optVegeterian.Checked = true;
                                break;
                            case "Vegan":
                                optVegan.Checked = true;
                                break;
                            case "Fruit":
                                optFruit.Checked = true;
                                break;
                            case "Gluten Free":
                                optGlutenFree.Checked = true;
                                break;

                            case "Lactose Free":
                                optLactoseFree.Checked = true;
                                break;

                        }



                       // chkAudio.Checked = Convert.ToBoolean(reader["Audi0"].ToString());
                        //chkVisual.Checked = Convert.ToBoolean(reader["Visual"].ToString());
                        //chkMobile.Checked = Convert.ToBoolean(reader["Mobile"].ToString());





                        

                        if (reader["Audio"].ToString() == "1")
                        {
                            chkAudio.Checked = true;

                        }
                        else
                        {
                            chkAudio.Checked = false;
                        }

                        if (reader["Visual"].ToString() == "1")
                        {
                            chkVisual.Checked = true;

                        }
                        else
                        {
                            chkVisual.Checked = false;
                        }

                        if (reader["Mobile"].ToString() == "1")
                        {
                            chkMobile.Checked = true;

                        }
                        else
                        {
                            chkMobile.Checked = false;
                        }
                        

                    }
                }

                reader.Close();
                connect.Close();

            }
        }


        protected bool VerifyForm()
        {
            if (txtFirstName.Text == string.Empty)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your first Name!";
                txtFirstName.Focus();
                return false;
            }
            else if (txtLastName.Text == string.Empty)
            {

                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your last Name!";
                txtLastName.Focus();
                return false;

            }
            else if (txtEmail.Text == string.Empty)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please provide your Email!";
                txtEmail.Focus();
                return false;


            }
            else if (txtConfirmEmail.Text != txtEmail.Text)
            {
                ErrorPanel.Visible = true;
                ErrorMessage.Text = "Please Confirm your Email!";

                txtConfirmEmail.Text = string.Empty;
                txtEmail.Focus();
                return false;

            }
            else if (lstRate.SelectedValue == "NULL")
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

        protected bool UpdateRegistration(string id)
        {

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
            string SQL = "UPDATE Registrations SET FirstName=@FirstName,LastName=@LastName,EmailAddress=@EmailAddress,Rate=@Rate,Lunch=@Lunch,Audio=@Audio,Visual=@Visual,Mobile=@Mobile,DateTimeModified=@DateTimeModified WHERE RegistrationId=@RegistrationID";
            using (SqlConnection connect = new SqlConnection(connectionString))
            {

                SqlCommand command = new SqlCommand(SQL, connect);

                command.Parameters.AddWithValue("@RegistrationID",id);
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
                command.Parameters.AddWithValue("@DateTimeModified", DateTime.Now);

                connect.Open();
                command.ExecuteNonQuery();

            }

            return true;


        }




        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("View.aspx?id=" + Request.QueryString["id"]);

        }


        protected void cmdUpdate_Click(object sender, EventArgs e)
        {


            if (VerifyForm() == true)
            {
                if (UpdateRegistration(Request.QueryString["id"]) == true)
                {
                    Response.Redirect("Dashboard.aspx");

                }
                else
                {
                    Response.Redirect("Error.aspx");
                }

            }
        }
    }
}