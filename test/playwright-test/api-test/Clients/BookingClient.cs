using System.Net.Http.Json;
using quizzler.api.test.Models;

namespace quizzler.api.test.Clients;

public class BookingClient(HttpClient client)
{
    public async Task<List<BookingId>> GetBookingsAsync()
    {
        return await client.GetFromJsonAsync<List<BookingId>>("/booking") ?? [];
    }
}
