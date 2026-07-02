using Flight_Booking_System.Repository;

namespace Flight_Booking_System.Services
{
    public class FlightServices : IFlightServices
    {
        private readonly IFlightRepository _FlightRepo;

        public FlightServices(IFlightRepository flightRepo)
        {
            _FlightRepo = flightRepo;
        }

        public void AddNewFlight(string FlightNumber, string SourceCity, string DestinationCity, DateTime DepartureTime, decimal Price, int AvailableSeats)
        {
            _FlightRepo.AddNewFlight(FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats);
        }

        public int Deletecustomers(int FlightId)
        {
            return _FlightRepo.Deletecustomers(FlightId);
        }

        public List<Flight> GetFLightDetails()
        {
            return _FlightRepo.GetFLightDetails();
        }

        public Flight SearchByFlightId(int FlightId)
        {
            return _FlightRepo.SearchByFlightId(FlightId);
        }

        public int UpdateFlightDetails(Flight flight)
        {
            return _FlightRepo.UpdateFlightDetails(flight);
        }
    }
}
