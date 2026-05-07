namespace CRMS.AdminClient
{
    partial class AdminDashboard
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

        private void InitializeComponent()
        {
            dgvCars = new DataGridView();
            dgvBookings = new DataGridView();
            btnAddCar = new Button();
            btnDeleteCar = new Button();
            btnApprove = new Button();
            btnReject = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            lblAvailableCars = new Label();
            lblBookings = new Label();
            btnCompleted = new Button();
            btnViewUsers = new Button();
            btnUpdateCar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCars).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // dgvCars
            // 
            dgvCars.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCars.Location = new Point(15, 90);
            dgvCars.Name = "dgvCars";
            dgvCars.RowHeadersWidth = 82;
            dgvCars.Size = new Size(980, 240);
            dgvCars.TabIndex = 0;
            // 
            // dgvBookings
            // 
            dgvBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookings.Location = new Point(15, 375);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.RowHeadersWidth = 82;
            dgvBookings.Size = new Size(980, 230);
            dgvBookings.TabIndex = 1;
            // 
            // btnAddCar
            // 
            btnAddCar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddCar.Location = new Point(15, 630);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(140, 45);
            btnAddCar.TabIndex = 7;
            btnAddCar.Text = "Add New Car";
            btnAddCar.Click += btnAddCar_Click;
            // 
            // btnDeleteCar
            // 
            btnDeleteCar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteCar.Location = new Point(161, 630);
            btnDeleteCar.Name = "btnDeleteCar";
            btnDeleteCar.Size = new Size(140, 45);
            btnDeleteCar.TabIndex = 6;
            btnDeleteCar.Text = "Delete Car";
            btnDeleteCar.Click += btnDeleteCar_Click;
            // 
            // btnApprove
            // 
            btnApprove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnApprove.BackColor = Color.LightGreen;
            btnApprove.Location = new Point(514, 630);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(145, 45);
            btnApprove.TabIndex = 5;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReject.BackColor = Color.MistyRose;
            btnReject.Location = new Point(678, 630);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(145, 45);
            btnReject.TabIndex = 4;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(15, 15);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh Data";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(875, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 40);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // lblAvailableCars
            // 
            lblAvailableCars.AutoSize = true;
            lblAvailableCars.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAvailableCars.Location = new Point(15, 65);
            lblAvailableCars.Name = "lblAvailableCars";
            lblAvailableCars.Size = new Size(213, 37);
            lblAvailableCars.TabIndex = 1;
            lblAvailableCars.Text = "Available Fleet:";
            // 
            // lblBookings
            // 
            lblBookings.AutoSize = true;
            lblBookings.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBookings.Location = new Point(15, 350);
            lblBookings.Name = "lblBookings";
            lblBookings.Size = new Size(366, 37);
            lblBookings.TabIndex = 0;
            lblBookings.Text = "Pending & Current Bookings:";
            // 
            // btnCompleted
            // 
            btnCompleted.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCompleted.Location = new Point(841, 630);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(140, 45);
            btnCompleted.TabIndex = 8;
            btnCompleted.Text = "Completed";
            btnCompleted.Click += btnCompleted_Click;
            // 
            // btnViewUsers
            // 
            btnViewUsers.Location = new Point(165, 15);
            btnViewUsers.Name = "btnViewUsers";
            btnViewUsers.Size = new Size(160, 40);
            btnViewUsers.TabIndex = 9;
            btnViewUsers.Text = "View Users";
            btnViewUsers.Click += btnViewUsers_Click;
            // 
            // btnUpdateCar
            // 
            btnUpdateCar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdateCar.Location = new Point(307, 630);
            btnUpdateCar.Name = "btnUpdateCar";
            btnUpdateCar.Size = new Size(140, 45);
            btnUpdateCar.TabIndex = 10;
            btnUpdateCar.Text = "Update";
            btnUpdateCar.Click += btnUpdateCar_Click;
            // 
            // AdminDashboard
            // 
            ClientSize = new Size(1008, 700);
            Controls.Add(btnUpdateCar);
            Controls.Add(btnViewUsers);
            Controls.Add(btnCompleted);
            Controls.Add(lblBookings);
            Controls.Add(lblAvailableCars);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(btnDeleteCar);
            Controls.Add(btnAddCar);
            Controls.Add(dgvBookings);
            Controls.Add(dgvCars);
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CRMS Admin Dashboard";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCars).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvCars;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Button btnAddCar;
        private System.Windows.Forms.Button btnDeleteCar;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblAvailableCars;
        private System.Windows.Forms.Label lblBookings;
        private Button btnCompleted;
        private Button btnViewUsers;
        private Button btnUpdateCar;
    }
}