using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRMS.Shared;
using System.Net.Http.Json;

namespace CRMS.CustomerClient
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/")
        };
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Validation: Make sure they didn't leave anything blank
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both a username and password.");
                return;
            }

            // 2. Map the Form data to our Shared User model
            var newUser = new User
            {
                Username = txtUsername.Text,
                PasswordHash = txtPassword.Text, // The API will hash this for us!
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Role = "Customer" // Defaulting to Customer for this form
            };

            try
            {
                // 3. Send the POST request to the API
                var response = await _client.PostAsJsonAsync("auth/register", newUser);

                // 4. Check the result
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Registration successful! You can now log in.");
                    this.Close(); // Close the pop-up
                }
                else
                {
                    // If the API says "Username taken", we show that error here
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Registration failed: {error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to the server: {ex.Message}");
            }
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
