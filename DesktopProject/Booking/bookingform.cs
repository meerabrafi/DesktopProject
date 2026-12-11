
#nullable disable
using projectfinal1.Booking;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopProject.Booking
{
    public partial class bookingform : Form
    {
        private BookingService _bookingService;

        public bookingform()
        {
            InitializeComponent();

            _bookingService = new BookingService();

            LoadBookings();
        }

        private void LoadBookings()
        {
            bookingTable.Rows.Clear();

            List<BookingModel> bookings = _bookingService.GetAllData();

            foreach (BookingModel b in bookings)
            {
                bookingTable.Rows.Add(
                    b.GetBookingId(),
                    b.GetBookingStatus(),
                    b.GetBookingDate()
                );
            }
        }

        private void bookingTable_Click(object sender, EventArgs e)
        {
            Tabletofield();
        }

        private void Tabletofield()
        {
            if (bookingTable.CurrentCell == null) return;

            int index = bookingTable.CurrentCell.RowIndex;

            if (index >= 0 &&
                bookingTable.Rows[index].Cells[0].Value != null)
            {
                txtBookingId.Text =
                    bookingTable.Rows[index].Cells[0].Value.ToString();

                txtBookingStatus.Text =
                    bookingTable.Rows[index].Cells[1].Value.ToString();

                txtBookingDate.Text =
                    bookingTable.Rows[index].Cells[2].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtBookingId.Text = "";
            txtBookingStatus.Text = "";
            txtBookingDate.Text = "";
        }


        private void Updatebutton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtBookingId.Text);

                bool result = _bookingService.UpdateBookingStatus(
                    id, txtBookingStatus.Text);

                if (result)
                {
                    LoadBookings();
                    ClearFields();

                    MessageBox.Show("Booking Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Booking Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Select a Booking from the Grid First");
            }
        }

        private void Deletebutton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtBookingId.Text);

                bool result = _bookingService.DeleteBooking(id);

                if (result)
                {
                    LoadBookings();
                    ClearFields();

                    MessageBox.Show("Booking Deleted Successfully");
                }
                else
                {
                    MessageBox.Show("Booking Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Select a Booking from the Grid First");
            }
        }

        private void searchbutton_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtBookingId.Text);

                BookingModel b =
                    _bookingService.SearchByBookingId(id);

                if (b == null)
                {
                    MessageBox.Show("Booking Not Found");
                    return;
                }

                txtBookingStatus.Text = b.GetBookingStatus();
                txtBookingDate.Text = b.GetBookingDate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Enter a Valid Booking ID");
            }
        }

        private void viewAllbutton_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void Resetbutton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void viewconfirmbutton_Click(object sender, EventArgs e)
        {
            bookingTable.Rows.Clear();

            List<BookingModel> bookings =
                _bookingService.GetConfirmedBookings();

            foreach (BookingModel b in bookings)
            {
                bookingTable.Rows.Add(
                    b.GetBookingId(),
                    b.GetBookingStatus(),
                    b.GetBookingDate()
                );
            }
        }

        private void Bookingbutton_Click(object sender, EventArgs e)
        {
            try
            {
                BookingModel booking = new BookingModel(
                    0,
                    txtBookingStatus.Text,
                    txtBookingDate.Text
                );

                _bookingService.AddBooking(booking);

                LoadBookings();
                ClearFields();

                MessageBox.Show("Booking Added Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to Add Booking");
            }
        }
    }
}
