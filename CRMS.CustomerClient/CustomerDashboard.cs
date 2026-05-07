using CRMS.Shared;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using CRMS.CustomerClient;

namespace CRMS.CustomerClient
{
    public partial class CustomerDashboard : Form
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/")
        };

        public CustomerDashboard()
        {
            InitializeComponent();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Initialize the client (ensure the port matches your running API)
                using var client = new HttpClient { BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/") };

                // 2. Fetch the list of cars from the API
                var cars = await client.GetFromJsonAsync<List<Car>>("cars");

                if (cars != null)
                {
                    // 3. Bind the data to the grid
                    dataGridView1.DataSource = cars;

                    // 4. Hide technical columns that the user shouldn't see
                    // We hide 'Id' because we use it behind the scenes for booking
                    if (dataGridView1.Columns["Id"] != null)
                        dataGridView1.Columns["Id"].Visible = false;

                    // We hide 'Rentals' because EF Core navigation properties look messy in a grid
                    if (dataGridView1.Columns["Rentals"] != null)
                        dataGridView1.Columns["Rentals"].Visible = false;
                }

                // 5. If the user is Admin/Staff, also refresh the Bookings grid
                var user = LoginForm.LoggedInUser;
                if (user != null && (user.Role == "Admin" || user.Role == "Staff"))
                {
                    var allBookings = await client.GetFromJsonAsync<List<Rental>>("bookings");
                    dgvBookings.DataSource = allBookings;

                    if (dgvBookings.Columns["Id"] != null)
                        dgvBookings.Columns["Id"].Visible = false;
                }
                else if (user != null)
                {
                    // Customer only sees their own bookings
                    var myBookings = await client.GetFromJsonAsync<List<Rental>>($"bookings/my?userId={user.Id}");
                    dgvBookings.DataSource = myBookings;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to API: {ex.Message}");
            }
        }
        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            // This creates the instance of your registration window
            RegisterForm regForm = new RegisterForm();

            // ShowDialog stops the user from clicking the main window until they finish registering
            regForm.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // A Customer should ONLY see these
            btnLoadCars.Visible = true;
            btnBookCar.Visible = true;
            btnLogout.Visible = true;

            // Load the data
            btnRefresh_Click(null, null);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear the current session data
            LoginForm.LoggedInUser = null;

            // This closes everything and restarts the app, 
            // which will trigger Program.cs to show the LoginForm again.
            Application.Restart();
        }

        private async void btnBookCar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            // Use 'dynamic' or the 'Car' class to ensure the ID is grabbed properly
            var selectedRow = dataGridView1.SelectedRows[0];
            int carId = (int)selectedRow.Cells["Id"].Value;

            var newRental = new Rental
            {
                CarId = carId,
                UserId = LoginForm.LoggedInUser.Id,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending"
            };

            using var client = new HttpClient { BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/") };
            var response = await client.PostAsJsonAsync("bookings", newRental);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Booking Successful!");
                btnLoadCars_Click(null, null);
            }
            else
            {
                var msg = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Error: {msg}");
            }
        }
        private async void btnLoadCars_Click(object sender, EventArgs e)
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/") };

                // 1. Load Cars into the top grid
                var cars = await client.GetFromJsonAsync<List<Car>>("cars");
                dataGridView1.DataSource = cars;

                // 2. Load Bookings into the bottom grid (Only if user is Admin/Staff)
                var user = LoginForm.LoggedInUser;
                if (user.Role == "Admin" || user.Role == "Staff")
                {
                    var bookings = await client.GetFromJsonAsync<List<Rental>>("bookings");
                    dgvBookings.DataSource = bookings;
                }
                else
                {
                    // Customers only see their own bookings (Section 6.1 Requirement)
                    var myBookings = await client.GetFromJsonAsync<List<Rental>>($"bookings/my?userId={user.Id}");
                    dgvBookings.DataSource = myBookings;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private async void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var booking = (Rental)dgvBookings.CurrentRow.DataBoundItem;

                if (booking.Status != "Pending")
                {
                    MessageBox.Show("You can only cancel bookings that are still 'Pending'. Please contact support for approved rentals.");
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to cancel this booking?", "Confirm", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using var client = new HttpClient { BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/") };
                    var response = await client.DeleteAsync($"/bookings/{booking.Id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Booking cancelled.");
                        btnRefresh_Click(null, null); // Refresh your grid
                    }
                }
            }
        }
    }
}
