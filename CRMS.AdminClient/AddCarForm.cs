using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using CRMS.Shared; // <-- This fixes the 'Car' error

namespace CRMS.AdminClient
{
    public partial class AddCarForm : Form
    {
        // This fixes the '_existingCar' error
        private Car _existingCar = null;

        public AddCarForm(Car car = null)
        {
            InitializeComponent();

            if (car != null)
            {
                _existingCar = car;
                this.Text = "Update Car Details";
                btnSave.Text = "Update Car";

                // Ensure these names (txtMake, txtModel, etc) match your Designer names
                txtMake.Text = car.Make;
                txtModel.Text = car.Model;
                txtYear.Text = car.Year.ToString();
                txtRate.Text = car.DailyRate.ToString();
                txtColour.Text = car.Colour;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtYear.Text, out int year) || !decimal.TryParse(txtRate.Text, out decimal rate))
                {
                    MessageBox.Show("Please enter valid numbers.");
                    return;
                }

                // Create the object to send
                var carData = new Car
                {
                    Id = _existingCar?.Id ?? 0, // Use existing ID if updating
                    Make = txtMake.Text,
                    Model = txtModel.Text,
                    Year = year,
                    DailyRate = rate,
                    Colour = txtColour.Text,
                    Status = _existingCar?.Status ?? "Available",
                    Category = _existingCar?.Category ?? "Standard",
                    LicencePlate = _existingCar?.LicencePlate ?? ("NEW-" + new Random().Next(100, 999))
                };

                using var client = new HttpClient { BaseAddress = new Uri("http://cnb-tech6263-crms.runasp.net/") };
                HttpResponseMessage response;

                if (_existingCar == null)
                {
                    // If no existing car, this is a NEW car
                    response = await client.PostAsJsonAsync("cars", carData);
                }
                else
                {
                    // If we have an existing car, this is an UPDATE
                    response = await client.PutAsJsonAsync($"cars/{_existingCar.Id}", carData);
                }

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(_existingCar == null ? "Car Added!" : "Car Updated!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error saving car data.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}