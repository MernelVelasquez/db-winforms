namespace GroceryApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            label3 = new Label();
            label4 = new Label();
            checkBox1 = new CheckBox();
            btnLogin = new Button();
            panel1 = new Panel();

            panel1.SuspendLayout();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F,
                FontStyle.Bold, GraphicsUnit.Point, 0);

            label1.Location = new Point(123, 32);
            label1.Name = "label1";
            label1.Size = new Size(144, 32);
            label1.TabIndex = 0;
            label1.Text = "Login Form";

            // txtUsername
            txtUsername.Location = new Point(80, 147);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Size = new Size(249, 31);
            txtUsername.TabIndex = 1;

            // txtPassword
            txtPassword.Location = new Point(80, 252);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(249, 31);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;

            // label3
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold",
                9F, FontStyle.Bold);

            label3.Location = new Point(80, 119);
            label3.Name = "label3";
            label3.Size = new Size(100, 25);
            label3.TabIndex = 3;
            label3.Text = "Username:";

            // label4
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold",
                9F, FontStyle.Bold);

            label4.Location = new Point(80, 224);
            label4.Name = "label4";
            label4.Size = new Size(94, 25);
            label4.TabIndex = 4;
            label4.Text = "Password:";

            // checkBox1
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(85, 289);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(162, 29);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = true;

            // btnLogin
            btnLogin.BackColor = SystemColors.MenuHighlight;
            btnLogin.Location = new Point(86, 349);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(243, 48);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // panel1
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(btnLogin);

            panel1.Location = new Point(215, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(402, 443);
            panel1.TabIndex = 7;

            // Form1
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(806, 481);

            Controls.Add(panel1);

            Name = "Form1";
            Text = "Login Form";

            panel1.ResumeLayout(false);
            panel1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label label3;
        private Label label4;
        private CheckBox checkBox1;
        private Button btnLogin;
        private Panel panel1;
    }
}