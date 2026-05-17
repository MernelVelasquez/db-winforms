using System;
using System.Linq;
using System.Windows.Forms;

namespace GroceryApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var user = db.Users
                    .FirstOrDefault(u =>
                        u.UserName.Trim() ==
                        txtUsername.Text.Trim());

                if (user != null)
                {
                    if (user.Password.Trim() ==
                        txtPassword.Text.Trim())
                    {
                        MessageBox.Show("Login Successful!");

                        Form2 form2 = new Form2();

                        form2.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Password");
                    }
                }
                else
                {
                    MessageBox.Show("No users found!");
                }
            }
        }
    }
}