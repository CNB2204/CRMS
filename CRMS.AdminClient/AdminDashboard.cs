using CRMS.CustomerClient;
using CRMS.Shared;
using System.Net.Http.Json;

namespace CRMS.AdminClient
{
    public partial class AdminDashboard : Form
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/")
        };

        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (LoginForm.LoggedInUser is not null)
            {
                dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                var user = (User)LoginForm.LoggedInUser;
                this.Text = $"CRMS Admin Panel - {user.FullName} ({user.Role})";

                // PERMISSION CHECK (Section 3.1 & 3.2 of Requirements)
                // Staff can see the dashboard, but ONLY Admin can Add or Delete cars.
                bool isAdmin = user.Role == "Admin";

                if (btnAddCar != null) btnAddCar.Visible = isAdmin;
                if (btnDeleteCar != null) btnDeleteCar.Visible = isAdmin;

                // Staff/Admin can both see Approve/Reject buttons
                btnApprove.Visible = true;
                btnReject.Visible = true;

                // Initial Data Load
                btnRefresh_Click(null, null);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Refresh the Available Cars Grid
                var cars = await _client.GetFromJsonAsync<List<Car>>("cars");
                dgvCars.DataSource = cars;

                if (dgvCars.Columns["Id"] != null) dgvCars.Columns["Id"].Visible = false;

                // 2. Refresh the Master Bookings Grid (For Staff/Admin Review)
                var bookings = await _client.GetFromJsonAsync<List<Rental>>("bookings");
                dgvBookings.DataSource = bookings;

                if (dgvBookings.Columns["Id"] != null) dgvBookings.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data Sync Error: {ex.Message}");
            }
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            AddCarForm addForm = new AddCarForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                btnRefresh_Click(null, null); // Refresh grids to show the new car
            }
        }

        private async void btnDeleteCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0) return;

            var selectedCar = (Car)dgvCars.SelectedRows[0].DataBoundItem;
            var confirm = MessageBox.Show($"Delete {selectedCar.Make} {selectedCar.Model}?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                var response = await _client.DeleteAsync($"/cars/{selectedCar.Id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Car removed.");
                    btnRefresh_Click(null, null);
                }
            }
        }

        private async void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a pending booking to approve.");
                return;
            }

            var selectedBooking = (Rental)dgvBookings.SelectedRows[0].DataBoundItem;
            var response = await _client.PutAsync($"/bookings/{selectedBooking.Id}/approve", null);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Booking Approved. Car status updated to Rented.");
                btnRefresh_Click(null, null);
            }
            else
            {
                MessageBox.Show("Error: Only 'Pending' bookings can be approved.");
            }
        }

        private async void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0) return;

            var selectedBooking = (Rental)dgvBookings.SelectedRows[0].DataBoundItem;
            var response = await _client.PutAsync($"/bookings/{selectedBooking.Id}/reject", null);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Booking Rejected.");
                btnRefresh_Click(null, null);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Ask for confirmation so they don't misclick
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                // Setting DialogResult to Retry tells Program.cs to loop back to login
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        private async void btnCompleted_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var bookingId = dgvBookings.CurrentRow.Cells["Id"].Value;

                // This hits your API to update status to 'Completed'
                var response = await _client.PutAsJsonAsync($"/bookings/{bookingId}/complete", new { });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Rental marked as Completed. Car is now Available.");
                    btnRefresh_Click(null, null); // Refresh grids
                }
            }
        }

        private void btnViewUsers_Click(object sender, EventArgs e)
        {
            UserListForm userForm = new UserListForm();
            userForm.ShowDialog();
        }

        private void btnUpdateCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count > 0)
            {
                var car = (Car)dgvCars.CurrentRow.DataBoundItem;
                AddCarForm editForm = new AddCarForm(car);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    btnRefresh_Click(null, null); // Refresh after update
                }
            }
        }
    }
}