namespace FBMS
{
    partial class Dashboard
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
            this.blnLogout = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnTrnsfer = new System.Windows.Forms.Button();
            this.btnWidro = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblClient = new System.Windows.Forms.Label();
            this.transaction_dgv = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.balance_lb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.add_amount_btn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.enter_amount_tb = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transaction_dgv)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // blnLogout
            // 
            this.blnLogout.BackColor = System.Drawing.Color.Red;
            this.blnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.blnLogout.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.blnLogout.Location = new System.Drawing.Point(0, 510);
            this.blnLogout.Margin = new System.Windows.Forms.Padding(2);
            this.blnLogout.Name = "blnLogout";
            this.blnLogout.Size = new System.Drawing.Size(196, 69);
            this.blnLogout.TabIndex = 13;
            this.blnLogout.Text = "Log Out";
            this.blnLogout.UseVisualStyleBackColor = false;
            this.blnLogout.Click += new System.EventHandler(this.blnLogout_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.btnTrnsfer);
            this.panel2.Controls.Add(this.btnWidro);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.lblClient);
            this.panel2.Controls.Add(this.blnLogout);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(196, 579);
            this.panel2.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkOrange;
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(0, 304);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(196, 69);
            this.button1.TabIndex = 19;
            this.button1.Text = "Profile";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnTrnsfer
            // 
            this.btnTrnsfer.BackColor = System.Drawing.Color.DarkOrange;
            this.btnTrnsfer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTrnsfer.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrnsfer.Location = new System.Drawing.Point(0, 235);
            this.btnTrnsfer.Margin = new System.Windows.Forms.Padding(2);
            this.btnTrnsfer.Name = "btnTrnsfer";
            this.btnTrnsfer.Size = new System.Drawing.Size(196, 69);
            this.btnTrnsfer.TabIndex = 18;
            this.btnTrnsfer.Text = "Fund Transfer";
            this.btnTrnsfer.UseVisualStyleBackColor = false;
            this.btnTrnsfer.Click += new System.EventHandler(this.btnTrnsfer_Click);
            // 
            // btnWidro
            // 
            this.btnWidro.BackColor = System.Drawing.Color.DarkOrange;
            this.btnWidro.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnWidro.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWidro.Location = new System.Drawing.Point(0, 166);
            this.btnWidro.Margin = new System.Windows.Forms.Padding(2);
            this.btnWidro.Name = "btnWidro";
            this.btnWidro.Size = new System.Drawing.Size(196, 69);
            this.btnWidro.TabIndex = 17;
            this.btnWidro.Text = "Withdraw Money";
            this.btnWidro.UseVisualStyleBackColor = false;
            this.btnWidro.Click += new System.EventHandler(this.btnWidro_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(0, 97);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(196, 69);
            this.button2.TabIndex = 16;
            this.button2.Text = "Dashboard";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblClient
            // 
            this.lblClient.BackColor = System.Drawing.Color.DarkSlateGray;
            this.lblClient.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClient.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClient.Location = new System.Drawing.Point(0, 0);
            this.lblClient.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(196, 97);
            this.lblClient.TabIndex = 15;
            this.lblClient.Text = "Client Portal";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // transaction_dgv
            // 
            this.transaction_dgv.BackgroundColor = System.Drawing.Color.MintCream;
            this.transaction_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.transaction_dgv.Location = new System.Drawing.Point(228, 97);
            this.transaction_dgv.Margin = new System.Windows.Forms.Padding(2);
            this.transaction_dgv.Name = "transaction_dgv";
            this.transaction_dgv.RowHeadersWidth = 51;
            this.transaction_dgv.RowTemplate.Height = 24;
            this.transaction_dgv.Size = new System.Drawing.Size(474, 448);
            this.transaction_dgv.TabIndex = 15;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.ForestGreen;
            this.panel3.Controls.Add(this.balance_lb);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(738, 96);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(227, 151);
            this.panel3.TabIndex = 16;
            // 
            // balance_lb
            // 
            this.balance_lb.AutoSize = true;
            this.balance_lb.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.balance_lb.Location = new System.Drawing.Point(14, 70);
            this.balance_lb.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.balance_lb.Name = "balance_lb";
            this.balance_lb.Size = new System.Drawing.Size(93, 44);
            this.balance_lb.TabIndex = 1;
            this.balance_lb.Text = "0.00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 29);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Account Balance";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(246, 45);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(291, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "Transaction History";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Controls.Add(this.add_amount_btn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.enter_amount_tb);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(738, 316);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(227, 229);
            this.panel1.TabIndex = 17;
            // 
            // add_amount_btn
            // 
            this.add_amount_btn.BackColor = System.Drawing.Color.Chocolate;
            this.add_amount_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.add_amount_btn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.add_amount_btn.FlatAppearance.BorderSize = 0;
            this.add_amount_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_amount_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_amount_btn.ForeColor = System.Drawing.Color.Transparent;
            this.add_amount_btn.Location = new System.Drawing.Point(0, 189);
            this.add_amount_btn.Margin = new System.Windows.Forms.Padding(0);
            this.add_amount_btn.Name = "add_amount_btn";
            this.add_amount_btn.Size = new System.Drawing.Size(227, 40);
            this.add_amount_btn.TabIndex = 72;
            this.add_amount_btn.Text = "Add Amount";
            this.add_amount_btn.UseVisualStyleBackColor = false;
            this.add_amount_btn.Click += new System.EventHandler(this.add_amount_btn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(37, 94);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Enter Amount";
            // 
            // enter_amount_tb
            // 
            this.enter_amount_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enter_amount_tb.Location = new System.Drawing.Point(12, 130);
            this.enter_amount_tb.Name = "enter_amount_tb";
            this.enter_amount_tb.Size = new System.Drawing.Size(204, 44);
            this.enter_amount_tb.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(5, 10);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(220, 37);
            this.label4.TabIndex = 0;
            this.label4.Text = "ADD Balance";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(976, 579);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.transaction_dgv);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Client";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.transaction_dgv)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button blnLogout;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView transaction_dgv;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label balance_lb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnTrnsfer;
        private System.Windows.Forms.Button btnWidro;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox enter_amount_tb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button add_amount_btn;
    }
}
