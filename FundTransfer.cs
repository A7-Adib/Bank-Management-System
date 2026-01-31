using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FBMS
{
    public partial class FundTransfer : Form
    {
        private readonly string conString =
            @"Data Source=localhost\sqlexpress;Initial Catalog=db1;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public FundTransfer()
        {
            InitializeComponent();
        }

        private void FundTransfer_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || Session.ClientId <= 0)
            {
                MessageBox.Show("Please login first.");
                new LogIn().Show();
                this.Close();
                return;
            }
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            string accNoText = account_no_tb.Text.Trim();
            string receiverName = acc_holder_name_tb.Text.Trim();
            string amountText = amount_transfer_tb.Text.Trim();

            if (accNoText == "")
            {
                MessageBox.Show("Please enter Account Number (Receiver Id).");
                account_no_tb.Focus();
                return;
            }

            if (amountText == "")
            {
                MessageBox.Show("Please enter Amount.");
                amount_transfer_tb.Focus();
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount))
            {
                MessageBox.Show("Invalid amount.");
                amount_transfer_tb.Focus();
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                amount_transfer_tb.Focus();
                return;
            }

            int receiverId = 0;

            if (int.TryParse(accNoText, out int rid))
            {
                receiverId = rid;
            }
            else
            {
                if (receiverName == "")
                {
                    MessageBox.Show("Enter receiver name if account number is not numeric.");
                    acc_holder_name_tb.Focus();
                    return;
                }

                receiverId = GetClientIdByName(receiverName);
                if (receiverId <= 0)
                {
                    MessageBox.Show("Receiver not found by name.");
                    return;
                }
            }

            if (receiverId == Session.ClientId)
            {
                MessageBox.Show("You cannot transfer to your own account.");
                return;
            }

            if (!ClientExists(receiverId))
            {
                MessageBox.Show("Receiver account not found.");
                return;
            }

            decimal senderBalance = GetBalance(Session.ClientId);
            if (senderBalance < amount)
            {
                MessageBox.Show("Insufficient balance.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();

                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            string senderSql = @"
INSERT INTO dbo.TRANSACTIONS (ClientId, TxnType, Amount, RelatedClientId)
VALUES (@cid, 'Transfer', @amt, @rid);";

                            using (SqlCommand cmd1 = new SqlCommand(senderSql, con, tx))
                            {
                                cmd1.Parameters.AddWithValue("@cid", Session.ClientId);
                                cmd1.Parameters.AddWithValue("@amt", amount);
                                cmd1.Parameters.AddWithValue("@rid", receiverId);
                                cmd1.ExecuteNonQuery();
                            }

                            string receiverSql = @"
INSERT INTO dbo.TRANSACTIONS (ClientId, TxnType, Amount, RelatedClientId)
VALUES (@cid, 'Deposit', @amt, @sid);";

                            using (SqlCommand cmd2 = new SqlCommand(receiverSql, con, tx))
                            {
                                cmd2.Parameters.AddWithValue("@cid", receiverId);
                                cmd2.Parameters.AddWithValue("@amt", amount);
                                cmd2.Parameters.AddWithValue("@sid", Session.ClientId);
                                cmd2.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Transfer successful!");
                ClearFields();

                new Dashboard().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transfer failed: " + ex.Message);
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

        private void fund_transfer_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ClearFields()
        {
            account_no_tb.Clear();
            acc_holder_name_tb.Clear();
            branch_tb.Clear();
            acc_type_tb.Clear();
            amount_transfer_tb.Clear();

            account_no_tb.Focus();
        }

        private bool ClientExists(int clientId)
        {
            string sql = "SELECT COUNT(1) FROM dbo.CLIENT WHERE Id = @id;";

            using (SqlConnection con = new SqlConnection(conString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private int GetClientIdByName(string name)
        {
            string sql = "SELECT TOP 1 Id FROM dbo.CLIENT WHERE Name = @name;";

            using (SqlConnection con = new SqlConnection(conString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                con.Open();

                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return 0;

                return Convert.ToInt32(result);
            }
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
    }
}
