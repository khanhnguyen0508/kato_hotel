using hotelWeb.BusinessLogic.Generic;
using hotelWeb.Model.Data;

namespace hotelWeb.BusinessLogic.Interfaces
{
    public interface IBookingService : IGenericService<Booking>
    {
        Task<IEnumerable<Booking>> ViewHistoryBookingAsync(int userId);
        Task AddServiceToBookingAsync(int bookingId, int serviceId);
    }
}
