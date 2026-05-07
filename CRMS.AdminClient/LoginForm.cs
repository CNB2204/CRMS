using CRMS.CustomerClient;
using CRMS.Shared;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace CRMS.AdminClient
{
    public partial class LoginForm : Form
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/")
        };

        // Static property so AdminDashboard can access the user info
        public static User LoggedInUser { get; set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var loginData = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };

                var response = await _client.PostAsJsonAsync("/auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var user = await response.Content.ReadFromJsonAsync<User>();

                    // SECURITY CHECK: Block customers from the Admin Software
                    if (user.Role != "Admin" && user.Role != "Staff")
                    {
                        MessageBox.Show("Access Denied: Customers must use the Customer App.",
                                        "Authorization Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    // Save user and close with OK result
                    LoggedInUser = user;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Login Failed: Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection Error: {ex.Message}");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.ShowDialog();
        }
    }
}