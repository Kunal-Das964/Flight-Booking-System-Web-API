using FlightBookingSystem.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Flight_Booking_System.Repository
{
    public class FlightRepository : IFlightRepository
    {
        private readonly DbConnectionFactory _Factory;

        public FlightRepository(DbConnectionFactory dbFactory)
        {
            _Factory = dbFactory;
        }

        //Get all flights
        public List<Flight> GetFLightDetails()
        {
            var flights = new List<Flight>();
            using (SqlConnection con = _Factory.CreateConnection())
            {
                con.Open();
                using(SqlCommand cmd = new SqlCommand("sp_GetAllFlights",con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            flights.Add(new Flight
                            {
                                FlightId = Convert.ToInt32(reader["FlightId"]),
                                FlightNumber = Convert.ToString(reader["FlightNumber"]),
                                SourceCity = Convert.ToString(reader["SourceCity"]),
                                DestinationCity = reader["DestinationCity"].ToString(),
                                AvailableSeats = Convert.ToInt32(reader["AvailableSeats"]),
                                Price = Convert.ToDecimal(reader["Price"]),
                                DepartureTime = Convert.ToDateTime(reader["DepartureTime"])
                            });
                        }
                    }
                }
                return flights;
            }
        }

        //Get flight by Id
        public Flight SearchByFlightId(int FlightId)
        {
            using (var con = _Factory.CreateConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetFlightById", con))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FlightId", FlightId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        if (reader.Read())
                        {
                            return new Flight
                            {
                                FlightId = Convert.ToInt32(reader["FlightId"]),
                                FlightNumber = Convert.ToString(reader["FlightNumber"]),
                                SourceCity = Convert.ToString(reader["SourceCity"]),
                                DepartureTime = Convert.ToDateTime(reader["DepartureTime"]),
                                DestinationCity = reader["DestinationCity"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                AvailableSeats = Convert.ToInt32(reader["AvailableSeats"])
                            };
                        }
                    }
                    return null;
                }
            }
        }

        //Add new flight
        public void AddNewFlight(string FlightNumber, string SourceCity, string DestinationCity, DateTime DepartureTime, decimal Price, int AvailableSeats)
        {

            using (var con = _Factory.CreateConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_InsertFlight", con))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FlightNumber", FlightNumber);
                    cmd.Parameters.AddWithValue("@SourceCity", SourceCity);
                    cmd.Parameters.AddWithValue("@DestinationCity", DestinationCity);
                    cmd.Parameters.AddWithValue("@DepartureTime", DepartureTime);
                    cmd.Parameters.AddWithValue("@Price", Price);
                    cmd.Parameters.AddWithValue("@AvailableSeats", AvailableSeats);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        //update flight details
        public int UpdateFlightDetails(Flight flight)
        {
            using (var con = _Factory.CreateConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_UpdateFlight", con))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FlightId", flight.FlightId);
                    cmd.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                    cmd.Parameters.AddWithValue("@SourceCity", flight.SourceCity);
                    cmd.Parameters.AddWithValue("@DestinationCity", flight.DestinationCity);
                    cmd.Parameters.AddWithValue("@DepartureTime", flight.DepartureTime);
                    cmd.Parameters.AddWithValue("@Price", flight.Price);
                    cmd.Parameters.AddWithValue("@AvailableSeats", flight.AvailableSeats);

                    return cmd.ExecuteNonQuery();
                }

            }
        }

        //Delete Flight
        public int Deletecustomers(int FlightId)
        {
            using (var con = _Factory.CreateConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_DeleteFlight", con))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FlightId", FlightId);

                    return cmd.ExecuteNonQuery();

                    //Console.WriteLine(n);
                    //Console.WriteLine(n.GetType());
                }

            }
        }
    }
}
