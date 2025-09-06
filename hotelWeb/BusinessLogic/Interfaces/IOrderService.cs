using hotelWeb.BusinessLogic.Generic;
using hotelWeb.Model.Data;

namespace hotelWeb.BusinessLogic.Interfaces
{
    public interface IOrderService : IGenericService<Order>
    {
        Task<Order> CreateOrderAsync(int bookingId);
    }
}
