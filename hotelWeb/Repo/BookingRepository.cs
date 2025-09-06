using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;
using Microsoft.EntityFrameworkCore;

namespace hotelWeb.Repo
{
    public class BookingRepository(AppDbContext context) : Repository<Booking>(context), IBookingRepository
    {
        public async Task<IEnumerable<Booking>> ViewHistoryBookingAsync(int userId)
        {
            return await _context.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();
        }
        public async Task AddServiceToBookingAsync(int bookingId, int serviceId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            var service = await _context.Services.FindAsync(serviceId);

            if (booking == null || service == null)
                throw new Exception();

            var bookingService = new BookingService
            {
                BookingId = bookingId,
                ServiceId = serviceId
            };

            _context.BookingServices.Add(bookingService);
            await _context.SaveChangesAsync();
        }
    }
}
