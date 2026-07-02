using FlightBookingClient.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FlightBookingClient.Services
{
    internal class FlightServices
    {
        private HttpClient _httpClient;

        public FlightServices()
        {
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors)=> true;

            _httpClient = new HttpClient(handler);

            _httpClient.BaseAddress =
                new Uri("http://localhost:5251/");

        }


        public async Task GetFlights()
        {
            var flights = await _httpClient.GetFromJsonAsync<List<Flight>>("api/Flight/GetAllDetails");


            foreach(var flight in flights)
            {
                Console.WriteLine(
                    $"{flight.FlightId} | " +
                    $"{flight.FlightNumber} | " +
                    $"{flight.SourceCity} -> " +
                    $"{flight.DestinationCity} | " +
                    $"{flight.Price}");
            }
        }

        public async Task SearchFlight(int id)
        {
            var flight = await _httpClient.GetFromJsonAsync<Flight>($"api/Flight/GetFlightBYId/{id}");

            if(flight != null)
            {
                Console.WriteLine($"{flight.FlightNumber} | " + $"{flight.SourceCity} -> " + $"{flight.DestinationCity}");
            }

            else
            {
                Console.WriteLine("Flight Not Found");
            }
        }

        public async Task AddFlight(Flight flight)
        {
            var url =
                $"api/flight?" +
                $"FlightNumber={flight.FlightNumber}" +
                $"&SourceCity={flight.SourceCity}" +
                $"&DestinationCity={flight.DestinationCity}" +
                $"&DepartureTime={flight.DepartureTime:yyyy-MM-ddTHH:mm:ss}" +
                $"&Price={flight.Price}" +
                $"&AvailableSeats={flight.AvailableSeats}";

            var response = await _httpClient.PostAsync(url, null);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Flight Added");
            }
            else
            {
                Console.WriteLine("Insert Failed");
            }
        }

       

        public async Task UpdateFlight(Flight flight)
        {
            var response =
                await _httpClient.PutAsJsonAsync(
                    $"api/flight/{flight.FlightId}",
                    flight);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Updated Successfully");
            }
            else
            {
                Console.WriteLine("Update Failed");
            }
        }

        

        public async Task DeleteFlight(int id)
        {
            var response =
                await _httpClient.DeleteAsync(
                    $"api/flight/{id}");

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Deleted Successfully");
            }
            else
            {
                Console.WriteLine("Delete Failed");
            }
        }
    }
}
