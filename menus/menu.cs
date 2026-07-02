using Flight_Booking_System.Repository;
using Flight_Booking_System.Services;
using FlightBookingSystem.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Channels;

namespace Flight_Booking_System.menus
{
    public class Menu
    {
        private readonly FlightRepository _flightRepository;

        public Menu()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
            string connectionString = "Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;TrustServerCertificate=True";

            DbConnectionFactory factory = new DbConnectionFactory(config);
            _flightRepository = new FlightRepository(factory);
            
        }
        public void DisplayMenu() {
            Console.WriteLine("Enter option for operations to be performed:");
            Console.WriteLine("Enter option for operations to be performed:"); 
            Console.WriteLine("1.Get all flights\n2.Get flights by Id\n3.Insert new flight\n4.Update existing flight\n5.Delete flight"); 
            int option = Convert.ToInt32(Console.ReadLine());
          
            switch (option)
            {
                // Get all flights
                case 1:

                    var flights = _flightRepository.GetFLightDetails();

                    foreach (var flight1 in flights)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"Flight Id : {flight1.FlightId}");
                        Console.WriteLine($"Flight Number : {flight1.FlightNumber}");
                        Console.WriteLine($"Source City : {flight1.SourceCity}");
                        Console.WriteLine($"Destination City : {flight1.DestinationCity}");
                        Console.WriteLine($"Departure Time : {flight1.DepartureTime}");
                        Console.WriteLine($"Price : {flight1.Price}");
                        Console.WriteLine($"Available Seats : {flight1.AvailableSeats}");
                    }

                    break;

                // Get flight by Id
                case 2:

                    Console.WriteLine("Enter Flight Id:");

                    int flightId = Convert.ToInt32(Console.ReadLine());

                    var flightDetails = _flightRepository.SearchByFlightId(flightId);

                    if (flightDetails != null)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"Flight Id : {flightDetails.FlightId}");
                        Console.WriteLine($"Flight Number : {flightDetails.FlightNumber}");
                        Console.WriteLine($"Source City : {flightDetails.SourceCity}");
                        Console.WriteLine($"Destination City : {flightDetails.DestinationCity}");
                        Console.WriteLine($"Departure Time : {flightDetails.DepartureTime}");
                        Console.WriteLine($"Price : {flightDetails.Price}");
                        Console.WriteLine($"Available Seats : {flightDetails.AvailableSeats}");
                    }
                    else
                    {
                        Console.WriteLine("Flight not found");
                    }

                    break;

                // Insert new flight
                case 3:

                    Console.WriteLine("Enter Flight Number:");
                    string flightNumber = Console.ReadLine();

                    Console.WriteLine("Enter Source City:");
                    string sourceCity = Console.ReadLine();

                    Console.WriteLine("Enter Destination City:");
                    string destinationCity = Console.ReadLine();

                    Console.WriteLine("Enter Departure Time (yyyy-mm-dd hh:mm:ss):");
                    DateTime departureTime = Convert.ToDateTime(Console.ReadLine());

                    Console.WriteLine("Enter Price:");
                    decimal price = Convert.ToDecimal(Console.ReadLine());

                    Console.WriteLine("Enter Available Seats:");
                    int availableSeats = Convert.ToInt32(Console.ReadLine());

                    _flightRepository.AddNewFlight(
                        flightNumber,
                        sourceCity,
                        destinationCity,
                        departureTime,
                        price,
                        availableSeats
                    );

                    Console.WriteLine("Flight inserted successfully");

                    break;

                // Update flight
                case 4:

                    Console.WriteLine("Enter Flight Id:");
                    int updateFlightId = Convert.ToInt32(Console.ReadLine());

                    Flight flight = new Flight();

                    Console.WriteLine("Enter Flight Number:");
                    flight.FlightNumber = Console.ReadLine();

                    Console.WriteLine("Enter Source City:");
                    flight.SourceCity = Console.ReadLine();

                    Console.WriteLine("Enter Destination City:");
                    flight.DestinationCity = Console.ReadLine();

                    Console.WriteLine("Enter Departure Time:");
                    flight.DepartureTime = Convert.ToDateTime(Console.ReadLine());

                    Console.WriteLine("Enter Price:");
                    flight.Price = Convert.ToDecimal(Console.ReadLine());

                    Console.WriteLine("Enter Available Seats:");
                    flight.AvailableSeats = Convert.ToInt32(Console.ReadLine());

                    int rowsUpdated = _flightRepository.UpdateFlightDetails(flight);

                    if (rowsUpdated > 0)
                    {
                        Console.WriteLine("Flight updated successfully");
                    }
                    else
                    {
                        Console.WriteLine("Flight update failed");
                    }

                    break;

                // Delete flight
                case 5:

                    Console.WriteLine("Enter Flight Id:");
                    int deleteFlightId = Convert.ToInt32(Console.ReadLine());

                    int rowsDeleted = _flightRepository.Deletecustomers(deleteFlightId);

                    if (rowsDeleted > 0)
                    {
                        Console.WriteLine("Flight deleted successfully");
                    }
                    else
                    {
                        Console.WriteLine("Flight not found");
                    }

                    break;

                default:

                    Console.WriteLine("Invalid Option");

                    break;
            }

        }
    }
}
