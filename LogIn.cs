using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            login_pass_tb.UseSystemPasswordChar = true;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            signUp su = new signUp();
            su.Show();
            this.Hide();
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            string name = user_name_tb.Text.Trim();
            string pass = login_pass_tb.Text;

            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                user_name_tb.Focus();
                return;
            }

            if (pass == "")
            {
                MessageBox.Show("Please enter Password.");
                login_pass_tb.Focus();
                return;
            }

            try
            {
                string conString = @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

                string query = "SELECT [Id], [Name], [Nid No] " +
                               "FROM [dbo].[CLIENT] " +
                               "WHERE [Name] = @name AND [Password] = @pass";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session.IsLoggedIn = true;
                            Session.ClientId = Convert.ToInt32(reader["Id"]);
                            Session.Name = reader["Name"].ToString();
                            Session.NidNo = reader["Nid No"].ToString();

                            MessageBox.Show("Login Successful!\nWelcome, " + Session.Name);

                            Dashboard d = new Dashboard();
                            d.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid NID No or Password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblClient_Click(object sender, EventArgs e)
        {
        }

        private void lblClient_Click_1(object sender, EventArgs e)
        {
        }
    }
}
