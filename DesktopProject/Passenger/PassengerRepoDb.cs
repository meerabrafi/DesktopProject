
#nullable disable
using DesktopProject.Flight;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace DesktopProject.Passenger
{  internal class PassengerRepository
    {
        private string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=PassengerDB;Integrated Security=True";

        public void SaveInFile(PassengerModel passenger)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Passenger (Name, Age, Gender, PassportNumber, SeatPreference, MealPreference) VALUES (@name, @age, @gender, @passport, @seat, @meal)";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", passenger.GetName());
                cmd.Parameters.AddWithValue("@age", passenger.GetAge());
                cmd.Parameters.AddWithValue("@gender", passenger.GetGender());
                cmd.Parameters.AddWithValue("@passport", passenger.GetPassportNumber());
                cmd.Parameters.AddWithValue("@seat", passenger.GetSeatPreference());
                cmd.Parameters.AddWithValue("@meal", passenger.GetMealPreference());

                cmd.ExecuteNonQuery();
            }
        }
        public void SaveAllDataIntoFile(List<PassengerModel> passengers)
        {
            // Abhi is method ko use nahi karna.
            // ID ko stable rakhne ke liye direct Update/Delete methods use honge.
        }
        public List<PassengerModel> GetPassengersFromFile()
        {
            List<PassengerModel> passengerModels = new List<PassengerModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Passenger";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int passengerId = Convert.ToInt32(reader["PassengerId"]);
                    string name = Convert.ToString(reader["Name"]);
                    int age = Convert.ToInt32(reader["Age"]);
                    string gender = Convert.ToString(reader["Gender"]);
                    string passportNumber = Convert.ToString(reader["PassportNumber"]);
                    string seat_preference = Convert.ToString(reader["SeatPreference"]);
                    string meal_preference = Convert.ToString(reader["MealPreference"]);

                    PassengerModel passenger = new PassengerModel(
                        passengerId, name, age, gender, passportNumber,
                        seat_preference, meal_preference);

                    passengerModels.Add(passenger);
                }
            }

            return passengerModels;
        }
        public void UpdatePassenger(int passengerId, string name)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Passenger SET Name = @name WHERE PassengerId = @id";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", passengerId);
                cmd.Parameters.AddWithValue("@name", name);

                cmd.ExecuteNonQuery();
            }
        }
        public void DeletePassenger(int passengerId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Passenger WHERE PassengerId = @id";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", passengerId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}

