using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class Profile : Form
    {
        private readonly string conString =
            @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Profile()
        {
            InitializeComponent();
        }

        private void Profile_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || Session.ClientId <= 0)
            {
                MessageBox.Show("Please login first.");
                new LogIn().Show();
                this.Close();
                return;
            }

            LoadProfileData();
        }

        private void LoadProfileData()
        {
            try
            {
                string sql = @"
SELECT
    [Name],
    [Nid No],
    [Dob],
    [Gender],
    [Phone No],
    [Address]
FROM dbo.CLIENT
WHERE [Id] = @id;";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", Session.ClientId);

                    con.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            name_tb.Text = r["Name"]?.ToString() ?? "";
                            nid_tb.Text = r["Nid No"]?.ToString() ?? "";

                            // DOB might be stored as NCHAR(10) in your table.
                            // Try parse; if fails keep today.
                            DateTime dob;
                            if (DateTime.TryParse(r["Dob"]?.ToString(), out dob))
                                dob_dtp.Value = dob;

                            string gender = r["Gender"]?.ToString() ?? "";
                            if (gender.Equals("Male", StringComparison.OrdinalIgnoreCase))
                                male_rbtn.Checked = true;
                            else if (gender.Equals("Female", StringComparison.OrdinalIgnoreCase))
                                female_rbtn.Checked = true;

                            phone_no_tb.Text = r["Phone No"]?.ToString() ?? "";
                            address_tb.Text = r["Address"]?.ToString() ?? "";
                        }
                        else
                        {
                            MessageBox.Show("Profile not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profile load error: " + ex.Message);
            }
        }

        private void update_profile_btn_Click(object sender, EventArgs e)
        {
            string name = name_tb.Text.Trim();
            string nid = nid_tb.Text.Trim();
            string phone = phone_no_tb.Text.Trim();
            string address = address_tb.Text.Trim();
            string gender = male_rbtn.Checked ? "Male" : (female_rbtn.Checked ? "Female" : "");
            DateTime dob = dob_dtp.Value.Date;

            if (name == "")
            {
                MessageBox.Show("Name is required.");
                name_tb.Focus();
                return;
            }

            if (nid == "")
            {
                MessageBox.Show("NID No is required.");
                nid_tb.Focus();
                return;
            }

            if (gender == "")
            {
                MessageBox.Show("Please select Gender.");
                return;
            }

            try
            {
                string sql = @"
UPDATE dbo.CLIENT
SET
    [Name] = @name,
    [Nid No] = @nid,
    [Dob] = @dob,
    [Gender] = @gender,
    [Phone No] = @phone,
    [Address] = @address
WHERE [Id] = @id;";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@nid", nid);
                    cmd.Parameters.AddWithValue("@dob", dob.ToString("yyyy-MM-dd")); 
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@id", Session.ClientId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Profile updated successfully.");

                    
                    }
                    else
                    {
                        MessageBox.Show("Update failed.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profile update error: " + ex.Message);
            }
        }

        private void update_password_btn_Click(object sender, EventArgs e)
        {
            string oldPass = old_pass_tb.Text;
            string newPass = new_pass_tb.Text;
            string confirmPass = confirm_new_pass_tb.Text;

            if (oldPass == "" || newPass == "" || confirmPass == "")
            {
                MessageBox.Show("Please fill all password fields.");
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("New Password and Confirm Password do not match.");
                return;
            }

            try
            {
                string checkSql = @"
SELECT COUNT(1)
FROM dbo.CLIENT
WHERE [Id] = @id AND [Password] = @old;";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                {
                    checkCmd.Parameters.AddWithValue("@id", Session.ClientId);
                    checkCmd.Parameters.AddWithValue("@old", oldPass);

                    con.Open();
                    int ok = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (ok != 1)
                    {
                        MessageBox.Show("Old password is incorrect.");
                        return;
                    }
                }

                string updateSql = @"
UPDATE dbo.CLIENT
SET [Password] = @new
WHERE [Id] = @id;";

                using (SqlConnection con2 = new SqlConnection(conString))
                using (SqlCommand updateCmd = new SqlCommand(updateSql, con2))
                {
                    updateCmd.Parameters.AddWithValue("@new", newPass);
                    updateCmd.Parameters.AddWithValue("@id", Session.ClientId);

                    con2.Open();
                    int rows = updateCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Password updated successfully.");
                        old_pass_tb.Clear();
                        new_pass_tb.Clear();
                        confirm_new_pass_tb.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Password update failed.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Password update error: " + ex.Message);
            }
        }

        private void blnLogout_Click(object sender, EventArgs e)
        {
            Session.IsLoggedIn = false;

        MessageBox.Show("Logged out successfully.");
            new LogIn().Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Dashboard().Show();
            this.Hide();
        }

        private void btnWidro_Click(object sender, EventArgs e)
        {
            new Withdraw().Show();
            this.Hide();
        }

        private void btnTrnsfer_Click(object sender, EventArgs e)
        {
            new FundTransfer().Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}
