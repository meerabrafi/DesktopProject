#nullable disable
using System.Data.SqlClient;

namespace DesktopProject.Flight
{
    internal class flightrepo
    {
        private string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=FlightDB;Integrated Security=True";

        public void SaveInFile(FlightModel flight)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "insert into Flight (FlightId, Destination, Price, Source, class) " +
                               "values (@no, @dest, @price, @source, @class)";
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@no", flight.GetFlightNumber());
                cmd.Parameters.AddWithValue("@dest", flight.GetDestination());
                cmd.Parameters.AddWithValue("@price", flight.GetTicketPrice());
                cmd.Parameters.AddWithValue("@source", flight.GetSource());
                cmd.Parameters.AddWithValue("@class", flight.GetTravelClass());
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveAllDataIntoFile(List<FlightModel> flights)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand del = new SqlCommand("delete from Flight", con, tran);
                    del.ExecuteNonQuery();

                    foreach (FlightModel flight in flights)
                    {
                        string query = "insert into Flight (FlightId, Destination, Price, Source, class) " +
                                       "values (@no, @dest, @price, @source, @class)";
                        SqlCommand cmd = new SqlCommand(query, con, tran);
                        cmd.Parameters.AddWithValue("@no", flight.GetFlightNumber());
                        cmd.Parameters.AddWithValue("@dest", flight.GetDestination());
                        cmd.Parameters.AddWithValue("@price", flight.GetTicketPrice());
                        cmd.Parameters.AddWithValue("@source", flight.GetSource());
                        cmd.Parameters.AddWithValue("@class", flight.GetTravelClass());
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public List<FlightModel> GetFlightsFromFile()
        {
            List<FlightModel> flightModels = new List<FlightModel>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "select * from Flight";
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int flight_no = Convert.ToInt32(reader["flight_no"]);
                    string destination = Convert.ToString(reader["destination"]);
                    string source = Convert.ToString(reader["source"]);
                    float ticket_price = float.Parse(reader["ticket_price"].ToString());
                    string travel_class = Convert.ToString(reader["travel_class"]);

                    FlightModel flight = new FlightModel(flight_no, destination, ticket_price, source, travel_class);
                    flightModels.Add(flight);
                }
            }
            return flightModels;
        }
    }
}