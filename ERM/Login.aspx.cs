using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERM.ERM
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public static string ComputeSha256Hash(string input)
        {
            // Validate input
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            // Create a SHA256 instance
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert input string to bytes
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // Compute hash
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // Convert hash bytes to hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // "x2" for lowercase hex
                }

                return sb.ToString();
            }
        }


        protected bool Authentication(String username, string password)
        {
            try 
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ERM"].ConnectionString;
                string SQL = "SELECT Username  from Users WHERE Username= @username AND Password = @Password;";

                using (SqlConnection connect = new SqlConnection(connectionString))
                {
                    bool result = false;
                    SqlCommand command = new SqlCommand(SQL, connect);
                    command.Parameters.AddWithValue("Username", username);
                    command.Parameters.AddWithValue("password", password);
                    
                    command.Connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows==true)
                    {
                        result = true;

                    }
                    reader.Close();
                    connect.Close();
                    return result;
                }
           

            }
           catch
            {
                return false;
            }
        }
        
        protected void cmdLogin_Click(object sender, EventArgs e)
        {

            if (Authentication(txtUsername.Text,ComputeSha256Hash (txtPassword.Text))==true)
            {
                System.Web.Security.FormsAuthentication.SetAuthCookie(txtUsername.Text,false);
                Response.Redirect("Manage/Dashboard.aspx");

            }
            else
            {
                txtUsername.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtUsername.Focus();

            }

        }

       

        protected void cmdHash_Click1(object sender, EventArgs e)
        {
            lblHash.Text = ComputeSha256Hash(txtPassword.Text);

        }
    }
}