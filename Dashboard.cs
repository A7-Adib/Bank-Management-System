using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class Dashboard : Form
    {
        private readonly string conString =
            @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || Session.ClientId <= 0)
            {
                MessageBox.Show("Please login first.");
                new LogIn().Show();
                this.Close();
                return;
            }

            ConfigureGrid();
            LoadBalance();
            LoadTransactions();
        }

        private void ConfigureGrid()
        {
            transaction_dgv.ReadOnly = true;
            transaction_dgv.AllowUserToAddRows = false;
            transaction_dgv.AllowUserToDeleteRows = false;
            transaction_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            transaction_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            transaction_dgv.MultiSelect = false;
        }

        private void LoadBalance()
        {
            try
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
                    cmd.Parameters.AddWithValue("@cid", Session.ClientId);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    decimal balance = 0;
                    if (result != null && result != DBNull.Value)
                        balance = Convert.ToDecimal(result);

                    balance_lb.Text = balance.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Balance load error: " + ex.Message);
                balance_lb.Text = "0.00";
            }
        }

        private void LoadTransactions()
        {
            try
            {
                string sql = @"
SELECT TOP (50)
    TxnId,
    TxnType,
    Amount,
    TxnDate,
    RelatedClientId
FROM dbo.TRANSACTIONS
WHERE ClientId = @cid
ORDER BY TxnDate DESC, TxnId DESC;";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@cid", Session.ClientId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        transaction_dgv.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction load error: " + ex.Message);
            }
        }

        private void add_amount_btn_Click(object sender, EventArgs e)
        {
            string amountText = enter_amount_tb.Text.Trim();

            if (amountText == "")
            {
                MessageBox.Show("Please enter amount.");
                enter_amount_tb.Focus();
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount))
            {
                MessageBox.Show("Invalid amount.");
                enter_amount_tb.Focus();
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                enter_amount_tb.Focus();
                return;
            }

            try
            {
                string sql = @"
INSERT INTO dbo.TRANSACTIONS (ClientId, TxnType, Amount, RelatedClientId)
VALUES (@cid, 'Deposit', @amt, NULL);";

                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@cid", Session.ClientId);
                    cmd.Parameters.AddWithValue("@amt", amount);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Balance added successfully!");

                enter_amount_tb.Clear();

                LoadBalance();
                LoadTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add balance failed: " + ex.Message);
            }
        }

        private void btnWidro_Click(object sender, EventArgs e)
        {
            Withdraw w = new Withdraw();
            w.Show();
            this.Hide();
        }

        private void btnTrnsfer_Click(object sender, EventArgs e)
        {
            FundTransfer ft = new FundTransfer();
            ft.Show();
            this.Hide();
        }

        private void blnLogout_Click(object sender, EventArgs e)
        {
            Session.IsLoggedIn = false;


        MessageBox.Show("Logged out successfully.");

            new LogIn().Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
