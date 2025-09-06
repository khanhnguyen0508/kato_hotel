using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.Repo
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> ViewHistoryBookingAsync(int userId);
        Task AddServiceToBookingAsync(int bookingId, int serviceId);
    }
}
