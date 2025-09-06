using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class BookingService(IBookingRepository repository, AppDbContext context) : GenericService<Booking>(repository, context), IBookingService
    {
        public async Task AddServiceToBookingAsync(int bookingId, int serviceId)
        {
            await repository.AddServiceToBookingAsync(bookingId, serviceId);
        }

        public async Task<IEnumerable<Booking>> ViewHistoryBookingAsync(int userId)
        {
            return await repository.ViewHistoryBookingAsync(userId);
        }
    }
}
