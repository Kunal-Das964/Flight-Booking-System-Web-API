namespace Flight_Booking_System.Repository
{
    public interface IFlightRepository
    {
        public List<Flight> GetFLightDetails();
        public Flight SearchByFlightId(int FlightId);
        public void AddNewFlight(string FlightNumber, string SourceCity, string DestinationCity, DateTime DepartureTime, decimal Price, int AvailableSeats);
        public int UpdateFlightDetails(Flight flight);
        public int Deletecustomers(int FlightId);
    }
}
