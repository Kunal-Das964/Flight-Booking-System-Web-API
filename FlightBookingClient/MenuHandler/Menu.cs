using FlightBookingClient.Model;
using FlightBookingClient.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightBookingClient.MenuHandler
{
    internal class Menu
    {
        FlightServices service = new FlightServices();

        bool exit = false;
        public async Task DisplayMenuAsync()
        {
            while (!exit)
            {
                Console.WriteLine("\n===== FLIGHT MENU =====");

                Console.WriteLine("1. View All Flights");
                Console.WriteLine("2. Search Flight By Id");
                Console.WriteLine("3. Add Flight");
                Console.WriteLine("4. Update Flight");
                Console.WriteLine("5. Delete Flight");
                Console.WriteLine("6. Exit");

                Console.Write("Enter Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        await service.GetFlights();
                        break;

                    case 2:

                        Console.Write("Enter Flight Id: ");

                        int searchId =
                            Convert.ToInt32(Console.ReadLine());

                        await service.SearchFlight(searchId);

                        break;

                    case 3:

                        Flight newFlight = new Flight();

                        Console.Write("Flight Number: ");
                        newFlight.FlightNumber =
                            Console.ReadLine();

                        Console.Write("Source City: ");
                        newFlight.SourceCity =
                            Console.ReadLine();

                        Console.Write("Destination City: ");
                        newFlight.DestinationCity =
                            Console.ReadLine();

                        Console.Write("Departure Time: ");
                        newFlight.DepartureTime =
                            Convert.ToDateTime(Console.ReadLine());

                        Console.Write("Price: ");
                        newFlight.Price =
                            Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Available Seats: ");
                        newFlight.AvailableSeats =
                            Convert.ToInt32(Console.ReadLine());

                        await service.AddFlight(newFlight);

                        break;

                    case 4:

                        Flight updateFlight = new Flight();

                        Console.Write("Flight Id: ");
                        updateFlight.FlightId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Flight Number: ");
                        updateFlight.FlightNumber =
                            Console.ReadLine();

                        Console.Write("Source City: ");
                        updateFlight.SourceCity =
                            Console.ReadLine();

                        Console.Write("Destination City: ");
                        updateFlight.DestinationCity =
                            Console.ReadLine();

                        Console.Write("Departure Time: ");
                        updateFlight.DepartureTime =
                            Convert.ToDateTime(Console.ReadLine());

                        Console.Write("Price: ");
                        updateFlight.Price =
                            Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Available Seats: ");
                        updateFlight.AvailableSeats =
                            Convert.ToInt32(Console.ReadLine());

                        await service.UpdateFlight(updateFlight);

                        break;

                    case 5:

                        Console.Write("Enter Flight Id: ");

                        int deleteId =
                            Convert.ToInt32(Console.ReadLine());

                        await service.DeleteFlight(deleteId);

                        break;

                    case 6:

                        exit = true;
                        break;

                    default:

                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}
