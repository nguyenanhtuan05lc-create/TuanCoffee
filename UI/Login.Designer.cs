namespace TuanCoffee.UI
{
    partial class Login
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
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            cmdCancel = new Button();
            cmdLogin = new Button();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(198, 176);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(307, 27);
            txtPassword.TabIndex = 12;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(198, 121);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(307, 27);
            txtUsername.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(64, 183);
            label2.Name = "label2";
            label2.Size = new Size(82, 23);
            label2.TabIndex = 10;
            label2.Text = "Mật khẩu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label3.Location = new Point(212, 31);
            label3.Name = "label3";
            label3.Size = new Size(146, 30);
            label3.TabIndex = 8;
            label3.Text = "ĐĂNG NHẬP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(64, 125);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 9;
            label1.Text = "Tên truy cập";
            // 
            // cmdCancel
            // 
            cmdCancel.Font = new Font("Segoe UI", 10F);
            cmdCancel.Location = new Point(371, 270);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(134, 40);
            cmdCancel.TabIndex = 7;
            cmdCancel.Text = "Hủy bỏ";
            cmdCancel.UseVisualStyleBackColor = true;
            cmdCancel.Click += cmdCancel_Click;
            // 
            // cmdLogin
            // 
            cmdLogin.Font = new Font("Segoe UI", 10F);
            cmdLogin.Location = new Point(121, 270);
            cmdLogin.Name = "cmdLogin";
            cmdLogin.Size = new Size(134, 40);
            cmdLogin.TabIndex = 6;
            cmdLogin.Text = "Đăng nhập";
            cmdLogin.UseVisualStyleBackColor = true;
            cmdLogin.Click += cmdLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 366);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cmdCancel);
            Controls.Add(cmdLogin);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label2;
        private Label label3;
        private Label label1;
        private Button cmdCancel;
        private Button cmdLogin;
    }
}