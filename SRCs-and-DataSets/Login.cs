using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollegeManagementSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password");
            }
            else
            {
                var expectedUsername = Environment.GetEnvironmentVariable("COLLEGE_ADMIN_USERNAME");
                var expectedPassword = Environment.GetEnvironmentVariable("COLLEGE_ADMIN_PASSWORD");

                if (String.IsNullOrWhiteSpace(expectedUsername) ||
                    String.IsNullOrEmpty(expectedPassword))
                {
                    MessageBox.Show(
                        "Administrator credentials are not configured. Set COLLEGE_ADMIN_USERNAME and COLLEGE_ADMIN_PASSWORD before starting the application.");
                    return;
                }

                var usernameMatches = String.Equals(
                    txtUsername.Text,
                    expectedUsername,
                    StringComparison.Ordinal);
                var passwordMatches = String.Equals(
                    txtPassword.Text,
                    expectedPassword,
                    StringComparison.Ordinal);

                if (usernameMatches && passwordMatches)
                {
                    Dashboard obj = new Dashboard();
                    obj.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Wrong username or password");
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        }
    }
