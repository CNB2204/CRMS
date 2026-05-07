namespace CRMS.CustomerClient
{
    partial class CustomerDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnLoadCars = new Button();
            dataGridView1 = new DataGridView();
            dgvBookings = new DataGridView();
            btnBookCar = new Button();
            btnLogout = new Button();
            lblCarTitle = new Label();
            lblBookTitle = new Label();
            btnCancelBooking = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // btnLoadCars
            // 
            btnLoadCars.Location = new Point(22, 26);
            btnLoadCars.Margin = new Padding(6, 6, 6, 6);
            btnLoadCars.Name = "btnLoadCars";
            btnLoadCars.Size = new Size(223, 75);
            btnLoadCars.TabIndex = 0;
            btnLoadCars.Text = "Refresh Data";
            btnLoadCars.Click += btnLoadCars_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 46;
            dataGridView1.Location = new Point(22, 181);
            dataGridView1.Margin = new Padding(6, 6, 6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1393, 384);
            dataGridView1.TabIndex = 1;
            // 
            // dgvBookings
            // 
            dgvBookings.ColumnHeadersHeight = 46;
            dgvBookings.Location = new Point(22, 651);
            dgvBookings.Margin = new Padding(6, 6, 6, 6);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.RowHeadersWidth = 82;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(1393, 384);
            dgvBookings.TabIndex = 2;
            // 
            // btnBookCar
            // 
            btnBookCar.Location = new Point(280, 1067);
            btnBookCar.Margin = new Padding(6, 6, 6, 6);
            btnBookCar.Name = "btnBookCar";
            btnBookCar.Size = new Size(334, 96);
            btnBookCar.TabIndex = 3;
            btnBookCar.Text = "Book Selected Car";
            btnBookCar.Click += btnBookCar_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1226, 26);
            btnLogout.Margin = new Padding(6, 6, 6, 6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(186, 75);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // lblCarTitle
            // 
            lblCarTitle.Location = new Point(22, 128);
            lblCarTitle.Margin = new Padding(6, 0, 6, 0);
            lblCarTitle.Name = "lblCarTitle";
            lblCarTitle.Size = new Size(186, 49);
            lblCarTitle.TabIndex = 9;
            lblCarTitle.Text = "Available Vehicles:";
            // 
            // lblBookTitle
            // 
            lblBookTitle.Location = new Point(22, 597);
            lblBookTitle.Margin = new Padding(6, 0, 6, 0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(186, 49);
            lblBookTitle.TabIndex = 10;
            lblBookTitle.Text = "Rental Bookings Management:";
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Location = new Point(778, 1067);
            btnCancelBooking.Margin = new Padding(6);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(334, 96);
            btnCancelBooking.TabIndex = 11;
            btnCancelBooking.Text = "Cancel Booking";
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // CustomerDashboard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1456, 1218);
            Controls.Add(btnCancelBooking);
            Controls.Add(btnLoadCars);
            Controls.Add(dataGridView1);
            Controls.Add(dgvBookings);
            Controls.Add(btnBookCar);
            Controls.Add(btnLogout);
            Controls.Add(lblCarTitle);
            Controls.Add(lblBookTitle);
            Margin = new Padding(6, 6, 6, 6);
            Name = "CustomerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CRMS Dashboard";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
        }

        private Button btnLoadCars;
        private DataGridView dataGridView1;
        private DataGridView dgvBookings;
        private Button btnBookCar;
        private Button btnLogout;
        private Label lblCarTitle;
        private Label lblBookTitle;
        private Button btnCancelBooking;
    }
}