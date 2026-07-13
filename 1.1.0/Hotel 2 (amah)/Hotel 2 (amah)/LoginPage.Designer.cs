namespace Hotel_2__amah_
{
    partial class LoginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            this.btn_logP_login = new Guna.UI2.WinForms.Guna2Button();
            this.input_logP_userName = new Guna.UI2.WinForms.Guna2TextBox();
            this.input_logP_pass = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.label_logP_error = new System.Windows.Forms.Label();
            this.linkLabel_login_forgetPass = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // btn_logP_login
            // 
            this.btn_logP_login.BorderRadius = 5;
            this.btn_logP_login.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_logP_login.CheckedState.FillColor = System.Drawing.Color.LimeGreen;
            this.btn_logP_login.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btn_logP_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_logP_login.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_logP_login.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_logP_login.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_logP_login.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_logP_login.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_logP_login.ForeColor = System.Drawing.Color.White;
            this.btn_logP_login.Image = ((System.Drawing.Image)(resources.GetObject("btn_logP_login.Image")));
            this.btn_logP_login.Location = new System.Drawing.Point(487, 342);
            this.btn_logP_login.Name = "btn_logP_login";
            this.btn_logP_login.Size = new System.Drawing.Size(131, 47);
            this.btn_logP_login.TabIndex = 0;
            this.btn_logP_login.Text = "Login";
            this.btn_logP_login.Click += new System.EventHandler(this.btn_logP_login_Click);
            // 
            // input_logP_userName
            // 
            this.input_logP_userName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_logP_userName.DefaultText = "admin";
            this.input_logP_userName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_logP_userName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_logP_userName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_logP_userName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_logP_userName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_logP_userName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_logP_userName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_logP_userName.Location = new System.Drawing.Point(422, 161);
            this.input_logP_userName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_logP_userName.Name = "input_logP_userName";
            this.input_logP_userName.PlaceholderText = "";
            this.input_logP_userName.SelectedText = "";
            this.input_logP_userName.Size = new System.Drawing.Size(287, 48);
            this.input_logP_userName.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.input_logP_userName.TabIndex = 1;
            // 
            // input_logP_pass
            // 
            this.input_logP_pass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_logP_pass.DefaultText = "admin";
            this.input_logP_pass.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_logP_pass.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_logP_pass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_logP_pass.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_logP_pass.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_logP_pass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_logP_pass.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_logP_pass.Location = new System.Drawing.Point(422, 270);
            this.input_logP_pass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_logP_pass.Name = "input_logP_pass";
            this.input_logP_pass.PasswordChar = '*';
            this.input_logP_pass.PlaceholderText = "";
            this.input_logP_pass.SelectedText = "";
            this.input_logP_pass.Size = new System.Drawing.Size(287, 48);
            this.input_logP_pass.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.input_logP_pass.TabIndex = 1;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(422, 116);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(129, 38);
            this.guna2HtmlLabel1.TabIndex = 2;
            this.guna2HtmlLabel1.Text = "User Name:";
            this.guna2HtmlLabel1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.AutoSize = false;
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(422, 225);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(129, 38);
            this.guna2HtmlLabel2.TabIndex = 2;
            this.guna2HtmlLabel2.Text = "Password:";
            this.guna2HtmlLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_logP_error
            // 
            this.label_logP_error.AutoSize = true;
            this.label_logP_error.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_logP_error.ForeColor = System.Drawing.Color.Red;
            this.label_logP_error.Location = new System.Drawing.Point(462, 452);
            this.label_logP_error.Name = "label_logP_error";
            this.label_logP_error.Size = new System.Drawing.Size(206, 16);
            this.label_logP_error.TabIndex = 3;
            this.label_logP_error.Text = "Wrong User Name Or Password";
            this.label_logP_error.Visible = false;
            // 
            // linkLabel_login_forgetPass
            // 
            this.linkLabel_login_forgetPass.AutoSize = true;
            this.linkLabel_login_forgetPass.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_login_forgetPass.Location = new System.Drawing.Point(483, 403);
            this.linkLabel_login_forgetPass.Name = "linkLabel_login_forgetPass";
            this.linkLabel_login_forgetPass.Size = new System.Drawing.Size(146, 21);
            this.linkLabel_login_forgetPass.TabIndex = 4;
            this.linkLabel_login_forgetPass.TabStop = true;
            this.linkLabel_login_forgetPass.Text = "Forget Password";
            this.linkLabel_login_forgetPass.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_login_forgetPass_LinkClicked);
            // 
            // LoginPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 494);
            this.Controls.Add(this.linkLabel_login_forgetPass);
            this.Controls.Add(this.label_logP_error);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.input_logP_pass);
            this.Controls.Add(this.input_logP_userName);
            this.Controls.Add(this.btn_logP_login);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "LoginPage";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btn_logP_login;
        private Guna.UI2.WinForms.Guna2TextBox input_logP_userName;
        private Guna.UI2.WinForms.Guna2TextBox input_logP_pass;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private System.Windows.Forms.Label label_logP_error;
        private System.Windows.Forms.LinkLabel linkLabel_login_forgetPass;
    }
}

