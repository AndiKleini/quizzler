namespace quizzler.api.test.Tests;

public class BookingTests : TestBase
{
    [Test]
    public async Task GetBookings_ReturnsNonEmptyList()
    {
        var bookings = await bookingClient.GetBookingsAsync();

        Assert.That(bookings, Is.Not.Empty);
    }
}
