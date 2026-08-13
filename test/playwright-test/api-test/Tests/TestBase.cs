using quizzler.api.test.Clients;
using quizzler.api.test.Configuration;

namespace quizzler.api.test.Tests;

public abstract class TestBase
{
    protected readonly BookingClient bookingClient = ServiceConfiguration.GetService<BookingClient>();
}
