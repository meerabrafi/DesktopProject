

#nullable disable
using DesktopProject.Flight;

namespace DesktopProject
{
    public partial class Flights : Form
    {
        private FlightService _flightService;

        public Flights()
        {
            InitializeComponent();
            _flightService = new FlightService();

            LoadFlights();
        }

        private void LoadFlights()
        {
            List<FlightModel> flights = _flightService.GetAllData();
            foreach (FlightModel flight in flights)
            {
                flightsTable.Rows.Add(flight.GetFlightNumber(), flight.GetDestination(),
                                      flight.GetSource(), flight.GetTicketPrice());
            }
        }

        private void flightsTable_Click(object sender, EventArgs e)
        {
            Tabletofield();
        }
        private void Tabletofield()
        {
            int index = flightsTable.CurrentCell.RowIndex;
            if (index >= 0)
            {
                string flightID = flightsTable.Rows[index].Cells[0].Value.ToString();
                string destination = flightsTable.Rows[index].Cells[1].Value.ToString();
                string source = flightsTable.Rows[index].Cells[2].Value.ToString();
                string price = flightsTable.Rows[index].Cells[3].Value.ToString();

                flightNoTextBox.Text = flightID;
                destinationTextBox.Text = destination;
                sourceTextBox.Text = source;
                PricetextBox.Text = price;
                CalculateSingleTotal();

            }
        }

        private void TicketTextBox_TextChanged(object sender, EventArgs e)
        {
            CalculateSingleTotal();
        }

        private void DiscountTextBox_TextChanged(object sender, EventArgs e)
        {
            CalculateSingleTotal();
        }


        private void CalculateSingleTotal()
        {
            string price = PricetextBox.Text;
            string tickets = TicketTextBox.Text;
            TicketTextBox.ForeColor = Color.Black;
            string discount = DiscountTextBox.Text;
            try
            {
                float fprice = float.Parse(price);
                int itickets = int.Parse(tickets);

                float fdiscount = 0;
                if (discount.Length > 0)
                {
                    fdiscount = float.Parse(discount);
                }

                float total = fprice * itickets - fdiscount;
                totalTextBox.Text = total.ToString();
            }
            catch (Exception ex)
            {
                totalTextBox.Text = "0";
                TicketTextBox.ForeColor = Color.Red;
            }
        }
        private void AddBookingToTable()
        {
            string flight = flightNoTextBox.Text;
            string price = PricetextBox.Text;
            string tickets = TicketTextBox.Text;
            string discount = DiscountTextBox.Text;
            string total = totalTextBox.Text;
            currentBooking.Rows.Add(flight, price, tickets, discount, total);
            CalculateGrandTotal();
        }
        private void CalculateGrandTotal()
        {
            float grandTotal = 0;

            foreach (DataGridViewRow row in currentBooking.Rows)
            {
                grandTotal = grandTotal + float.Parse(row.Cells[4].Value.ToString());
            }

            gTotalLabel.Text = grandTotal.ToString();
        }

        private void DiscountTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                AddBookingToTable();
                TicketTextBox.Text = "0";
                DiscountTextBox.Text = "0";
                flightsTable.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddBookingToTable();
        }



        private void flightsTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Tabletofield();
                TicketTextBox.Focus();
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Grand Total: " + gTotalLabel.Text);
        }
    }
}


    
