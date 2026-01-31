namespace FBMS
{
    partial class LogIn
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
            this.sign_link = new System.Windows.Forms.LinkLabel();
            this.login_btn = new System.Windows.Forms.Button();
            this.login_pass_tb = new System.Windows.Forms.TextBox();
            this.login_pass = new System.Windows.Forms.Label();
            this.user_name_tb = new System.Windows.Forms.TextBox();
            this.login_user = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // sign_link
            // 
            this.sign_link.AutoSize = true;
            this.sign_link.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sign_link.Location = new System.Drawing.Point(341, 314);
            this.sign_link.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.sign_link.Name = "sign_link";
            this.sign_link.Size = new System.Drawing.Size(63, 20);
            this.sign_link.TabIndex = 4;
            this.sign_link.TabStop = true;
            this.sign_link.Text = "Sign up";
            this.sign_link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // login_btn
            // 
            this.login_btn.BackColor = System.Drawing.Color.LightSeaGreen;
            this.login_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_btn.ForeColor = System.Drawing.Color.Transparent;
            this.login_btn.Location = new System.Drawing.Point(192, 250);
            this.login_btn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.login_btn.Name = "login_btn";
            this.login_btn.Size = new System.Drawing.Size(132, 48);
            this.login_btn.TabIndex = 21;
            this.login_btn.Text = "LOGIN";
            this.login_btn.UseVisualStyleBackColor = false;
            this.login_btn.Click += new System.EventHandler(this.login_btn_Click);
            // 
            // login_pass_tb
            // 
            this.login_pass_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_pass_tb.Location = new System.Drawing.Point(248, 184);
            this.login_pass_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.login_pass_tb.Name = "login_pass_tb";
            this.login_pass_tb.Size = new System.Drawing.Size(207, 26);
            this.login_pass_tb.TabIndex = 19;
            // 
            // login_pass
            // 
            this.login_pass.AutoSize = true;
            this.login_pass.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_pass.Location = new System.Drawing.Point(94, 184);
            this.login_pass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.login_pass.Name = "login_pass";
            this.login_pass.Size = new System.Drawing.Size(100, 22);
            this.login_pass.TabIndex = 17;
            this.login_pass.Text = "Password :";
            // 
            // user_name_tb
            // 
            this.user_name_tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.user_name_tb.Location = new System.Drawing.Point(248, 132);
            this.user_name_tb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.user_name_tb.Name = "user_name_tb";
            this.user_name_tb.Size = new System.Drawing.Size(207, 26);
            this.user_name_tb.TabIndex = 20;
            // 
            // login_user
            // 
            this.login_user.AutoSize = true;
            this.login_user.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_user.Location = new System.Drawing.Point(94, 132);
            this.login_user.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.login_user.Name = "login_user";
            this.login_user.Size = new System.Drawing.Size(102, 22);
            this.login_user.TabIndex = 18;
            this.login_user.Text = "Username :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(124, 314);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(213, 22);
            this.label3.TabIndex = 18;
            this.label3.Text = "Don\'t have any Account?";
            // 
            // lblClient
            // 
            this.lblClient.BackColor = System.Drawing.Color.LightBlue;
            this.lblClient.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClient.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClient.Location = new System.Drawing.Point(0, 0);
            this.lblClient.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(532, 94);
            this.lblClient.TabIndex = 22;
            this.lblClient.Text = "Log In";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblClient.Click += new System.EventHandler(this.lblClient_Click_1);
            // 
            // LogIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 384);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.login_btn);
            this.Controls.Add(this.login_pass_tb);
            this.Controls.Add(this.login_pass);
            this.Controls.Add(this.user_name_tb);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.login_user);
            this.Controls.Add(this.sign_link);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LogIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LogIn";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel sign_link;
        private System.Windows.Forms.Button login_btn;
        private System.Windows.Forms.TextBox login_pass_tb;
        private System.Windows.Forms.Label login_pass;
        private System.Windows.Forms.TextBox user_name_tb;
        private System.Windows.Forms.Label login_user;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblClient;
    }
}