using HotelListing.Api.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.Api.Controllers;
//base url/api/hotel // route for the controller, api/[controller] means that the route will be api/hotels because the controller name is HotelsController
[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{
    private static readonly List<Hotel> Hotels = new List<Hotel>
    {
        new Hotel { Id = 1, Name = "Hotel 1", Address = "Address 1", Rating = 4.5 },
        new Hotel { Id = 2, Name = "Hotel 2", Address = "Address 2", Rating = 4.0 },
        new Hotel { Id = 3, Name = "Hotel 3", Address = "Address 3", Rating = 3.5 }
    };
    // GET: api/<HotelsController>
    [HttpGet]
    //action result is a type that represents the result of an action method, it can be a view, a json result, a redirect, etc. in this case we are returning a json result with the list of hotels
    public ActionResult<IEnumerable<Hotel>> Get()
    {
        return Ok(Hotels); // bultin method that returns a 200 status code with the data, in this case the list of hotels
    }

    // GET api/<HotelsController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = Hotels.FirstOrDefault(h => h.Id == id); // linq method that returns the first hotel that matches the id, if no hotel is found it returns null
        if (hotel == null)
        {
            return NotFound(); // returns a 404 status code if the hotel is not found
        }
        return Ok(hotel); // returns a 200 status code with the hotel data
    }

    // POST api/<HotelsController>
    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel hotel)
    {
        if (hotel == null)
        {
            return BadRequest(); // returns a 400 status code if the hotel data is null
        }else if (Hotels.Any(h => h.Id == hotel.Id))
        {
            return Conflict(); // returns a 409 status code if a hotel with the same id already exists
        }
        Hotels.Add(hotel); // adds the hotel to the list of hotels
        return CreatedAtAction(nameof(Get), new { id = hotel.Id }, hotel); // returns a 201 status code with the hotel data and the location of the new hotel, nameof(get) is a way to get the name of the method, in this case the get method that returns a hotel by id, new { id = hotel.Id } is an anonymous object that contains the id of the new hotel, hotel is the data of the new hotel
    }

    // PUT api/<HotelsController>/5
    [HttpPut("{id}")]
    public ActionResult<Hotel> Put(int id, [FromBody] Hotel hotel)
    {
        if (hotel == null || hotel.Id != id)
        {
            return BadRequest(); // returns a 400 status code if the hotel data is null or the id in the url does not match the id in the hotel data
        }
        var existingHotel = Hotels.FirstOrDefault(h => h.Id == id); // linq method that returns the first hotel that matches the id, if no hotel is found it returns null
        if (existingHotel == null)
        {
            return NotFound(); // returns a 404 status code if the hotel is not found
        }
        existingHotel.Name = hotel.Name; // updates the name of the existing hotel with the name of the new hotel
        existingHotel.Address = hotel.Address; // updates the address of the existing hotel with the address of the new hotel
        existingHotel.Rating = hotel.Rating; // updates the rating of the existing hotel with the rating of the new hotel
        return Ok(existingHotel); // returns a 200 status code with the updated hotel data
    }

    // DELETE api/<HotelsController>/5
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var hotel = Hotels.FirstOrDefault(h => h.Id == id);
        if (hotel == null)
        {
            return NotFound(); // returns a 404 status code if the hotel is not found
        }
        Hotels.Remove(hotel);
        return NoContent(); // returns a 204 status code indicating the hotel was successfully deleted  
    }
}
