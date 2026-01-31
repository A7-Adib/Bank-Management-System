namespace FBMS
{
    partial class Withdraw
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblClient = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.acc_no_tb = new System.Windows.Forms.TextBox();
            this.cancle_btn = new System.Windows.Forms.Button();
            this.submit_btn = new System.Windows.Forms.Button();
            this.back_btn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.amount_tb = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblClient
            // 
            this.lblClient.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClient.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClient.Location = new System.Drawing.Point(0, 0);
            this.lblClient.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(713, 97);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "WITHDRAW ";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblClient.Click += new System.EventHandler(this.lblClient_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.lblClient);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(713, 97);
            this.panel1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(98, 197);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 22);
            this.label1.TabIndex = 13;
            this.label1.Text = "Account Number :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // acc_no_tb
            // 
            this.acc_no_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acc_no_tb.Location = new System.Drawing.Point(342, 198);
            this.acc_no_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.acc_no_tb.Name = "acc_no_tb";
            this.acc_no_tb.ReadOnly = true;
            this.acc_no_tb.Size = new System.Drawing.Size(207, 26);
            this.acc_no_tb.TabIndex = 14;
            this.acc_no_tb.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cancle_btn
            // 
            this.cancle_btn.BackColor = System.Drawing.Color.Firebrick;
            this.cancle_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancle_btn.ForeColor = System.Drawing.Color.Transparent;
            this.cancle_btn.Location = new System.Drawing.Point(196, 377);
            this.cancle_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cancle_btn.Name = "cancle_btn";
            this.cancle_btn.Size = new System.Drawing.Size(132, 48);
            this.cancle_btn.TabIndex = 15;
            this.cancle_btn.Text = "Clear";
            this.cancle_btn.UseVisualStyleBackColor = false;
            this.cancle_btn.Click += new System.EventHandler(this.cancle_btn_Click);
            // 
            // submit_btn
            // 
            this.submit_btn.BackColor = System.Drawing.Color.Blue;
            this.submit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.submit_btn.ForeColor = System.Drawing.Color.Transparent;
            this.submit_btn.Location = new System.Drawing.Point(362, 379);
            this.submit_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.submit_btn.Name = "submit_btn";
            this.submit_btn.Size = new System.Drawing.Size(132, 48);
            this.submit_btn.TabIndex = 15;
            this.submit_btn.Text = "Submit";
            this.submit_btn.UseVisualStyleBackColor = false;
            this.submit_btn.Click += new System.EventHandler(this.submit_btn_Click);
            // 
            // back_btn
            // 
            this.back_btn.BackColor = System.Drawing.Color.SeaGreen;
            this.back_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_btn.ForeColor = System.Drawing.Color.Transparent;
            this.back_btn.Location = new System.Drawing.Point(274, 457);
            this.back_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(132, 48);
            this.back_btn.TabIndex = 15;
            this.back_btn.Text = "Back";
            this.back_btn.UseVisualStyleBackColor = false;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(168, 251);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 22);
            this.label2.TabIndex = 13;
            this.label2.Text = "Enater Amount :";
            this.label2.Click += new System.EventHandler(this.label1_Click);
            // 
            // amount_tb
            // 
            this.amount_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount_tb.Location = new System.Drawing.Point(342, 251);
            this.amount_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.amount_tb.Name = "amount_tb";
            this.amount_tb.Size = new System.Drawing.Size(207, 26);
            this.amount_tb.TabIndex = 14;
            // 
            // Withdraw
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 579);
            this.Controls.Add(this.back_btn);
            this.Controls.Add(this.submit_btn);
            this.Controls.Add(this.cancle_btn);
            this.Controls.Add(this.amount_tb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.acc_no_tb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Withdraw";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Withdraw";
            this.Load += new System.EventHandler(this.Withdraw_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox acc_no_tb;
        private System.Windows.Forms.Button cancle_btn;
        private System.Windows.Forms.Button submit_btn;
        private System.Windows.Forms.Button back_btn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox amount_tb;
    }
}
