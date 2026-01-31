using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class Withdraw : Form
    {
        private readonly string conString =
            @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Withdraw()
        {
            InitializeComponent();
        }

        private void Withdraw_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || Session.ClientId <= 0)
            {
                MessageBox.Show("Please login first.");
                new LogIn().Show();
                this.Close();
                return;
            }

            acc_no_tb.Text = Session.ClientId.ToString();
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            string accText = acc_no_tb.Text.Trim();
            string amountText = amount_tb.Text.Trim();

            if (accText == "")
            {
                MessageBox.Show("Please enter Account Number.");
                acc_no_tb.Focus();
                return;
            }

            if (!int.TryParse(accText, out int clientId))
            {
                MessageBox.Show("Account Number must be numeric (Client Id).");
                acc_no_tb.Focus();
                return;
            }

            if (clientId != Session.ClientId)
            {
                MessageBox.Show("You can only withdraw from your own account.");
                return;
            }

            if (amountText == "")
            {
                MessageBox.Show("Please enter Amount.");
                amount_tb.Focus();
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount))
            {
                MessageBox.Show("Invalid amount.");
                amount_tb.Focus();
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                amount_tb.Focus();
                return;
            }

            decimal balance = GetBalance(Session.ClientId);
            if (balance < amount)
            {
                MessageBox.Show("Insufficient balance.");
                return;
            }

            try
            {
                string sql = @"
INSERT INTO dbo.TRANSACTIONS (ClientId, TxnType, Amount, RelatedClientId)
VALUES (@cid, 'Withdraw', @amt, NULL);";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@cid", Session.ClientId);
                    cmd.Parameters.AddWithValue("@amt", amount);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Withdraw successful!");
                ClearFields();

                new Dashboard().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Withdraw failed: " + ex.Message);
            }
        }

        private void cancle_btn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            new Dashboard().Show();
            this.Close();
        }

        private void ClearFields()
        {
            acc_no_tb.Text = Session.ClientId.ToString();
            amount_tb.Clear();
            amount_tb.Focus();
        }

        private decimal GetBalance(int clientId)
        {
            string sql = @"
SELECT
    ISNULL(SUM(
        CASE
            WHEN TxnType = 'Deposit' THEN Amount
            WHEN TxnType = 'Withdraw' THEN -Amount
            WHEN TxnType = 'Transfer' THEN -Amount
            ELSE 0
        END
    ), 0) AS Balance
FROM dbo.TRANSACTIONS
WHERE ClientId = @cid;";

            using (SqlConnection con = new SqlConnection(conString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@cid", clientId);
                con.Open();

                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return 0;
                return Convert.ToDecimal(result);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblClient_Click(object sender, EventArgs e)
        {
        }

        private void withdraw_details_panel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
