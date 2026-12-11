using DesktopProject.Flight;
#nullable disable
using DesktopProject.Flight;
using DesktopProject.Passenger;

namespace DesktopProject
{
    public partial class Passengers : Form
    {
        private PassengerService _passengerService;

        public Passengers()
        {
            InitializeComponent();
            _passengerService = new PassengerService();

            LoadPassengers();
        }
        private void LoadPassengers()
        {
            passengerTable.Rows.Clear();
            List<PassengerModel> passengers = _passengerService.GetAllData();
            foreach (PassengerModel p in passengers)
            {
                passengerTable.Rows.Add(p.GetPassengerId(), p.GetName(), p.GetAge(),
                                        p.GetGender(), p.GetPassportNumber(),
                                        p.GetSeatPreference(), p.GetMealPreference());
            }
        }
        private void passengerTable_Click(object sender, EventArgs e)
        {
            Tabletofield();
        }

        private void Tabletofield()
        {
            if (passengerTable.CurrentCell == null) return;

            int index = passengerTable.CurrentCell.RowIndex;
            if (index >= 0 && passengerTable.Rows[index].Cells[0].Value != null)
            {
                idTextBox.Text = passengerTable.Rows[index].Cells[0].Value.ToString();
                nameTextBox.Text = passengerTable.Rows[index].Cells[1].Value.ToString();
                ageTextBox.Text = passengerTable.Rows[index].Cells[2].Value.ToString();
                genderTextBox.Text = passengerTable.Rows[index].Cells[3].Value.ToString();
                passportTextBox.Text = passengerTable.Rows[index].Cells[4].Value.ToString();
                seatTextBox.Text = passengerTable.Rows[index].Cells[5].Value.ToString();
                mealTextBox.Text = passengerTable.Rows[index].Cells[6].Value.ToString();
            }
        }
        private void ClearFields()
        {
            idTextBox.Text = "";
            nameTextBox.Text = "";
            ageTextBox.Text = "";
            genderTextBox.Text = "";
            passportTextBox.Text = "";
            seatTextBox.Text = "";
            mealTextBox.Text = "";
        }

        private void addButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                PassengerModel passenger = new PassengerModel();
                passenger.SetName(nameTextBox.Text);
                passenger.SetAge(int.Parse(ageTextBox.Text));
                passenger.SetGender(genderTextBox.Text);
                passenger.SetPassportNumber(passportTextBox.Text);
                passenger.SetSeatPreference(seatTextBox.Text);
                passenger.SetMealPreference(mealTextBox.Text);

                _passengerService.SavePassenger(passenger);
                LoadPassengers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sahi data likho (Age number honi chahiye)");
            }

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(idTextBox.Text);
                _passengerService.UpdatePassenger(id, nameTextBox.Text);
                LoadPassengers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Select a passenger first.");
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(idTextBox.Text);
                _passengerService.DeletePassenger(id);
                LoadPassengers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Select a passenger first.");
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(idTextBox.Text);
                PassengerModel p = _passengerService.SearchById(id);

                if (p == null)
                {
                    MessageBox.Show("Passenger not found.");
                    return;
                }

                nameTextBox.Text = p.GetName();
                ageTextBox.Text = p.GetAge().ToString();
                genderTextBox.Text = p.GetGender();
                passportTextBox.Text = p.GetPassportNumber();
                seatTextBox.Text = p.GetSeatPreference();
                mealTextBox.Text = p.GetMealPreference();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Passenger ID must be a number.");
            }
        }

        private void viewAllButton_Click(object sender, EventArgs e)
        {
            LoadPassengers();
        }

        private void resetButton_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
    }

