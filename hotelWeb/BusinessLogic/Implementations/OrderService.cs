using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class OrderService(IOrderRepository repository, AppDbContext context) : GenericService<Order>(repository, context), IOrderService
    {
        public async Task<Order> CreateOrderAsync(int bookingId)
        {
            return await repository.CreateOrderAsync(bookingId);
        }
    }
}
