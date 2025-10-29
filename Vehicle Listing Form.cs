using Assignment_10._3.Models;
using Assignment_10._3.Services;

namespace Assignment_10._3
{
    public partial class VehicleListingForm : Form
    {
        CRUD crud = new CRUD();

        public VehicleListingForm()
        {
            InitializeComponent();
        }

        private void VehicleListingForm_Load(object sender, EventArgs e)
        {
            // do not use "context" class directly in front end
            CarsDataTable.DataSource = crud.GetCarRecords();

            // disable input fields on load
            VINTextBox.Enabled = false;
            
            // buttons on load
            SubmitBtn.Enabled = false;
            UpdateBtn.Enabled = false;
        }

        private void AddVehicleBtn_Click(object sender, EventArgs e)
        {
            VINTextBox.Text = crud.GenerateRandomVIN();

            // buttons
            SubmitBtn.Enabled = false;
            UpdateBtn.Enabled = false;
            AddVehicleBtn.Enabled = false;
            SubmitBtn.Enabled = true;

            // Clear text boxes
            MakeTextBox.Clear();
            ModelTextBox.Clear();
            YearTextBox.Clear();
            PriceTextBox.Clear();

            // input fields
            VINTextBox.Enabled = false;
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(VINTextBox.Text) &&
                !string.IsNullOrEmpty(MakeTextBox.Text) &&
                !string.IsNullOrEmpty(ModelTextBox.Text) &&
                !string.IsNullOrEmpty(YearTextBox.Text) &&
                !string.IsNullOrEmpty(PriceTextBox.Text))
            {
                Car newCar = new Car
                {
                    VIN = VINTextBox.Text,
                    Make = MakeTextBox.Text,
                    Model = ModelTextBox.Text,
                    Year = int.Parse(YearTextBox.Text),
                    Price = decimal.Parse(PriceTextBox.Text)
                };

                // Add record to database
                crud.AddCarRecord(newCar);
                MessageBox.Show("Vehicle added successfully!");

                // Clear input fields
                VINTextBox.Clear();
                MakeTextBox.Clear();
                ModelTextBox.Clear();
                YearTextBox.Clear();
                PriceTextBox.Clear();

                // Refresh data grid
                CarsDataTable.DataSource = crud.GetCarRecords();

                // control button states
                SubmitBtn.Enabled = false;
                AddVehicleBtn.Enabled = true;

            }
            else
            {
                MessageBox.Show("Please fill in all fields.");
            }
        }

        private void SelectBtn_Click(object sender, EventArgs e)
        {
            var selectedCar = (Car)CarsDataTable.CurrentRow.DataBoundItem;
            if (selectedCar != null)
            {
                VINTextBox.Text = selectedCar.VIN;
                MakeTextBox.Text = selectedCar.Make;
                ModelTextBox.Text = selectedCar.Model;
                YearTextBox.Text = selectedCar.Year.ToString();
                PriceTextBox.Text = selectedCar.Price.ToString("F2");

                // control button states
                SubmitBtn.Enabled = false;
                AddVehicleBtn.Enabled = false;
                UpdateBtn.Enabled = true;
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(VINTextBox.Text) &&
                !string.IsNullOrEmpty(MakeTextBox.Text) &&
                !string.IsNullOrEmpty(ModelTextBox.Text) &&
                !string.IsNullOrEmpty(YearTextBox.Text) &&
                !string.IsNullOrEmpty(PriceTextBox.Text))
            {
                var vin = VINTextBox.Text;
                var updatedCar = crud.GetCarByVIN(vin);
                updatedCar.Make = MakeTextBox.Text;
                updatedCar.Model = ModelTextBox.Text;
                updatedCar.Year = int.Parse(YearTextBox.Text);
                updatedCar.Price = decimal.Parse(PriceTextBox.Text);

                // Update record in database
                crud.UpdateCarRecord(VINTextBox.Text, updatedCar);
                MessageBox.Show("Vehicle updated successfully!");

                // Clear input fields
                VINTextBox.Clear();
                MakeTextBox.Clear();
                ModelTextBox.Clear();
                YearTextBox.Clear();
                PriceTextBox.Clear();

                // Refresh data grid
                CarsDataTable.DataSource = crud.GetCarRecords();

                // control button states
                UpdateBtn.Enabled = false;
                AddVehicleBtn.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please fill in all fields.");
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            var selectedCar = (Car)CarsDataTable.CurrentRow.DataBoundItem;
            if (selectedCar != null)
            {
                crud.DeleteCarRecord(selectedCar.VIN);
                MessageBox.Show("Vehicle deleted successfully!");

                // Refresh data grid
                CarsDataTable.DataSource = crud.GetCarRecords();

                // control button states
                UpdateBtn.Enabled = false;
                AddVehicleBtn.Enabled = true;
            }
        }
    }
}
