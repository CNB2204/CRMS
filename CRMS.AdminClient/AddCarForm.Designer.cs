using System.Windows.Forms;

namespace CRMS.AdminClient
{
    partial class AddCarForm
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
            this.txtMake = new TextBox();
            this.txtModel = new TextBox();
            this.txtYear = new TextBox();
            this.txtRate = new TextBox();
            this.lblMake = new Label();
            this.lblModel = new Label();
            this.lblYear = new Label();
            this.lblRate = new Label();
            this.btnSave = new Button();
            this.lblColour = new Label();
            this.txtColour = new TextBox();
            this.SuspendLayout();

            // Labels & TextBoxes locations
            this.lblMake.Text = "Make:";
            this.lblMake.Location = new System.Drawing.Point(30, 30);

            this.txtMake.Location = new System.Drawing.Point(140, 27);
            this.txtMake.Size = new System.Drawing.Size(200, 23);

            this.lblModel.Text = "Model:";
            this.lblModel.Location = new System.Drawing.Point(30, 75);

            this.txtModel.Location = new System.Drawing.Point(140, 72);
            this.txtModel.Size = new System.Drawing.Size(200, 23);

            this.lblYear.Text = "Year:";
            this.lblYear.Location = new System.Drawing.Point(30, 120);

            this.txtYear.Location = new System.Drawing.Point(140, 117);
            this.txtYear.Size = new System.Drawing.Size(200, 23);

            this.lblRate.Text = "Daily Rate:";
            this.lblRate.Location = new System.Drawing.Point(30, 165);

            this.txtRate.Location = new System.Drawing.Point(140, 162);
            this.txtRate.Size = new System.Drawing.Size(200, 23);

            this.lblColour.Text = "Colour:";
            this.lblColour.Location = new System.Drawing.Point(30, 210);

            this.txtColour.Location = new System.Drawing.Point(140, 207);
            this.txtColour.Size = new System.Drawing.Size(200, 23);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(140, 260);
            this.btnSave.Size = new System.Drawing.Size(200, 45);
            this.btnSave.Text = "Save New Car";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // AddCarForm
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.Controls.Add(this.lblMake);
            this.Controls.Add(this.txtMake);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.txtRate);
            this.Controls.Add(this.lblColour);
            this.Controls.Add(this.txtColour);
            this.Controls.Add(this.btnSave);
            this.Name = "AddCarForm";
            this.Text = "Add New Vehicle";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private TextBox txtMake;
        private TextBox txtModel;
        private TextBox txtYear;
        private TextBox txtRate;
        private Label lblMake;
        private Label lblModel;
        private Label lblYear;
        private Label lblRate;
        private Button btnSave;
        private Label lblColour;
        private TextBox txtColour;
    }
}