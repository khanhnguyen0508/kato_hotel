using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;
using Microsoft.EntityFrameworkCore;

namespace hotelWeb.Repo
{
    public class OrderRepository(AppDbContext context) : Repository<Order>(context), IOrderRepository
    {
        public async Task<Order> CreateOrderAsync(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room).ThenInclude(r => r.RoomType)
                .Include(b => b.BookingServices).ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new Exception("Booking không tồn tại");

            var roomPrice = booking.Room?.RoomType?.Price ?? 0;
            var servicePrice = booking.BookingServices?.Sum(bs => bs.Service.Price) ?? 0;
            var total = roomPrice + servicePrice;

            var order = new Order { BookingId = booking.Id, TotalPrice = total };

            _context.Orderings.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }
}
