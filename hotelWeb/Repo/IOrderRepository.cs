using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.Repo
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> CreateOrderAsync(int bookingId);
    }
}
