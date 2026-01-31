using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class signUp : Form
    {
        public signUp()
        {
            InitializeComponent();
        }

        private void login_user_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            string name = name_tb.Text.Trim();
            string ageText = age_tb.Text.Trim();
            string nid = nid_tb.Text.Trim();
            string phoneText = phone_no_tb.Text.Trim();
            string address = address_tb.Text.Trim();
            string pass = pass_tb.Text;
            string confirm = confirm_pass_tb.Text;

            if (name == "")
            {
                MessageBox.Show("Name is required.");
                name_tb.Focus();
                return;
            }

            if (ageText == "")
            {
                MessageBox.Show("Age is required.");
                age_tb.Focus();
                return;
            }

            if (!int.TryParse(ageText, out int age) || age <= 0 || age > 120)
            {
                MessageBox.Show("Age must be a valid number (1-120).");
                age_tb.Focus();
                return;
            }

            if (nid == "")
            {
                MessageBox.Show("NID No is required.");
                nid_tb.Focus();
                return;
            }

            string dob = dob_dtp.Value.ToString("yyyy-MM-dd");

            string gender = "";
            if (male_rbtn.Checked) gender = "Male";
            else if (female_rbtn.Checked) gender = "Female";
            else
            {
                MessageBox.Show("Please select Gender.");
                return;
            }

            if (phoneText == "")
            {
                MessageBox.Show("Phone No is required.");
                phone_no_tb.Focus();
                return;
            }

            if (!decimal.TryParse(phoneText, out decimal phone) || phone <= 0)
            {
                MessageBox.Show("Phone No must be numeric.");
                phone_no_tb.Focus();
                return;
            }

            if (address == "")
            {
                MessageBox.Show("Address is required.");
                address_tb.Focus();
                return;
            }

            if (pass == "")
            {
                MessageBox.Show("Password is required.");
                pass_tb.Focus();
                return;
            }

            if (pass.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.");
                pass_tb.Focus();
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("Password and Confirm Password do not match.");
                confirm_pass_tb.Focus();
                return;
            }

            try
            {
                string conString = @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

                string query =
                    "INSERT INTO CLIENT ([Name], [Age], [Nid No], [Dob], [Gender], [Phone No], [Address], [Password]) " +
                    "VALUES (@name, @age, @nid, @dob, @gender, @phone, @address, @password)";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@nid", nid);
                    cmd.Parameters.AddWithValue("@dob", dob);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@password", pass);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Registration Successful!");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Registration Failed. Try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            name_tb.Clear();
            age_tb.Clear();
            nid_tb.Clear();
            phone_no_tb.Clear();
            address_tb.Clear();
            pass_tb.Clear();
            confirm_pass_tb.Clear();

            male_rbtn.Checked = false;
            female_rbtn.Checked = false;

            dob_dtp.Value = DateTime.Now;
            name_tb.Focus();
        }

        private void login_link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn lg = new LogIn();
            lg.Show();
            this.Hide();
        }
    }
}
