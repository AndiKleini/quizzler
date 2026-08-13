namespace quizzler.api.test.Tests;

public class BookingTests : TestBase
{
  /*
   * Problem Statement : 
   *  1. Write some more tests for 
   *    a. Post the booking https://restful-booker.herokuapp.com/apidoc/index.html#api-Booking-CreateBooking
   *    b. Get the booking https://restful-booker.herokuapp.com/apidoc/index.html#api-Booking-GetBookings
   *    c. In cleanup, delete the booking https://restful-booker.herokuapp.com/apidoc/index.html#api-Booking-DeleteBooking
   *    
   *    
   *    * Below is an example for API Test *
   */

  [Test]
  public async Task GetBookings_ReturnsNonEmptyList()
  {
    var bookings = await bookingClient.GetBookingsAsync();
    Console.WriteLine($"Number of bookings found : {bookings.Count}");
    Assert.That(bookings, Is.Not.Empty);
  }

}
