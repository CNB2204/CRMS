using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using CRMS.Shared;

namespace CRMS.AdminClient
{
    public partial class UserListForm : Form
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/")
        };

        public UserListForm()
        {
            InitializeComponent();
        }

        private async void UserListForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Fetch the list of users from your API endpoint
                var users = await _client.GetFromJsonAsync<List<User>>("/auth/users");

                if (users != null)
                {
                    dgvUsers.DataSource = users;

                    // Hide sensitive info like passwords if they are in the model
                    if (dgvUsers.Columns.Contains("Password"))
                        dgvUsers.Columns["Password"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load users: {ex.Message}");
            }
        }
    }
}