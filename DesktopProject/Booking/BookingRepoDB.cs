

#nullable disable
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace projectfinal1.Booking
{
    internal class BookingRepo
    {
        private string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BookingDB;Integrated Security=True";

        public void SaveInDatabase(BookingModel booking)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Booking (BookingStatus, BookingDate) VALUES (@status, @date)";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@status", booking.GetBookingStatus());
                cmd.Parameters.AddWithValue("@date", booking.GetBookingDate());

                cmd.ExecuteNonQuery();
            }
        }

        public List<BookingModel> GetBookingsFromFile()
        {
            List<BookingModel> bookings = new List<BookingModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Booking";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["BookingId"]);
                    string status = Convert.ToString(reader["BookingStatus"]);
                    string date = Convert.ToString(reader["BookingDate"]);

                    BookingModel booking = new BookingModel(
                        id, status, date);

                    bookings.Add(booking);
                }
            }

            return bookings;
        }

        public void UpdateBooking(int bookingId, string status)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Booking SET BookingStatus = @status WHERE BookingId = @id";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", bookingId);
                cmd.Parameters.AddWithValue("@status", status);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBooking(int bookingId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Booking WHERE BookingId = @id";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", bookingId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
