using Flight_Booking_System.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Flight_Booking_System.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FlightController : ControllerBase
    {
        private readonly IFlightRepository _services;

        public FlightController(IFlightRepository services)
        {
            _services = services;
        }

        [HttpGet]
        public IActionResult GetAllDetails()
        {
            return Ok(_services.GetFLightDetails());
        }

        [HttpGet("{FlightID}")]
        public IActionResult GetFlightById(int FlightID)
        {
            return Ok(_services.SearchByFlightId(FlightID));
        }

        [HttpPost]
        public IActionResult Post(string FlightNumber, string SourceCity, string DestinationCity, DateTime DepartureTime, decimal Price, int AvailableSeats)
        {
            _services.AddNewFlight(FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats);
            return Ok("New Flight Added!");
        }

        [HttpPut]
        public IActionResult Put(Flight flight)
        {
            _services.UpdateFlightDetails(flight);
            return Ok("Update Successfull!");
        }

        [HttpDelete]
        public IActionResult DeleteFlight(int FlightId)
        {
            _services.Deletecustomers(FlightId);
            return Ok("Flight Delete Successfull!");
        }
    }
}
