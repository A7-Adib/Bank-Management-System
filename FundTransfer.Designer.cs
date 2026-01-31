namespace FBMS
{
    partial class FundTransfer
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
            this.back_btn = new System.Windows.Forms.Button();
            this.submit_btn = new System.Windows.Forms.Button();
            this.cancle_btn = new System.Windows.Forms.Button();
            this.acc_holder_name_tb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.account_no_tb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.branch_tb = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.acc_type_tb = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.amount_transfer_tb = new System.Windows.Forms.TextBox();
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
            this.lblClient.Size = new System.Drawing.Size(753, 97);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Fund Transfer";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // back_btn
            // 
            this.back_btn.BackColor = System.Drawing.Color.SeaGreen;
            this.back_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_btn.ForeColor = System.Drawing.Color.Transparent;
            this.back_btn.Location = new System.Drawing.Point(274, 571);
            this.back_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(132, 48);
            this.back_btn.TabIndex = 22;
            this.back_btn.Text = "Back";
            this.back_btn.UseVisualStyleBackColor = false;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click);
            // 
            // submit_btn
            // 
            this.submit_btn.BackColor = System.Drawing.Color.Blue;
            this.submit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.submit_btn.ForeColor = System.Drawing.Color.Transparent;
            this.submit_btn.Location = new System.Drawing.Point(362, 494);
            this.submit_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.submit_btn.Name = "submit_btn";
            this.submit_btn.Size = new System.Drawing.Size(132, 48);
            this.submit_btn.TabIndex = 23;
            this.submit_btn.Text = "Submit";
            this.submit_btn.UseVisualStyleBackColor = false;
            this.submit_btn.Click += new System.EventHandler(this.submit_btn_Click);
            // 
            // cancle_btn
            // 
            this.cancle_btn.BackColor = System.Drawing.Color.Firebrick;
            this.cancle_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancle_btn.ForeColor = System.Drawing.Color.Transparent;
            this.cancle_btn.Location = new System.Drawing.Point(196, 492);
            this.cancle_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cancle_btn.Name = "cancle_btn";
            this.cancle_btn.Size = new System.Drawing.Size(132, 48);
            this.cancle_btn.TabIndex = 24;
            this.cancle_btn.Text = "Clear";
            this.cancle_btn.UseVisualStyleBackColor = false;
            this.cancle_btn.Click += new System.EventHandler(this.cancle_btn_Click);
            // 
            // acc_holder_name_tb
            // 
            this.acc_holder_name_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acc_holder_name_tb.Location = new System.Drawing.Point(326, 273);
            this.acc_holder_name_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.acc_holder_name_tb.Name = "acc_holder_name_tb";
            this.acc_holder_name_tb.Size = new System.Drawing.Size(207, 26);
            this.acc_holder_name_tb.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 277);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(201, 22);
            this.label2.TabIndex = 18;
            this.label2.Text = "Account Holder Name :";
            // 
            // account_no_tb
            // 
            this.account_no_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.account_no_tb.Location = new System.Drawing.Point(326, 224);
            this.account_no_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.account_no_tb.Name = "account_no_tb";
            this.account_no_tb.Size = new System.Drawing.Size(207, 26);
            this.account_no_tb.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(99, 228);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 22);
            this.label1.TabIndex = 19;
            this.label1.Text = "Enater Account Number :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.lblClient);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(753, 97);
            this.panel1.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(179, 324);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 22);
            this.label3.TabIndex = 18;
            this.label3.Text = "Branch Name :";
            // 
            // branch_tb
            // 
            this.branch_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.branch_tb.Location = new System.Drawing.Point(326, 324);
            this.branch_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.branch_tb.Name = "branch_tb";
            this.branch_tb.Size = new System.Drawing.Size(207, 26);
            this.branch_tb.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(172, 370);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 22);
            this.label4.TabIndex = 18;
            this.label4.Text = "Acccount Type :";
            // 
            // acc_type_tb
            // 
            this.acc_type_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acc_type_tb.Location = new System.Drawing.Point(326, 370);
            this.acc_type_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.acc_type_tb.Name = "acc_type_tb";
            this.acc_type_tb.Size = new System.Drawing.Size(207, 26);
            this.acc_type_tb.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(177, 415);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 22);
            this.label5.TabIndex = 18;
            this.label5.Text = "Enter Amount :";
            // 
            // amount_transfer_tb
            // 
            this.amount_transfer_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount_transfer_tb.Location = new System.Drawing.Point(326, 415);
            this.amount_transfer_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.amount_transfer_tb.Name = "amount_transfer_tb";
            this.amount_transfer_tb.Size = new System.Drawing.Size(207, 26);
            this.amount_transfer_tb.TabIndex = 20;
            // 
            // FundTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 640);
            this.Controls.Add(this.back_btn);
            this.Controls.Add(this.submit_btn);
            this.Controls.Add(this.cancle_btn);
            this.Controls.Add(this.amount_transfer_tb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.acc_type_tb);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.branch_tb);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.acc_holder_name_tb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.account_no_tb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FundTransfer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FundTransfercs";
            this.Load += new System.EventHandler(this.FundTransfer_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Button back_btn;
        private System.Windows.Forms.Button submit_btn;
        private System.Windows.Forms.Button cancle_btn;
        private System.Windows.Forms.TextBox acc_holder_name_tb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox account_no_tb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox branch_tb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox acc_type_tb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox amount_transfer_tb;
    }
}
