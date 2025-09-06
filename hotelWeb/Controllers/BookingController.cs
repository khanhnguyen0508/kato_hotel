using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.BusinessLogic.StateMachines;
using hotelWeb.Controllers.Base;
using hotelWeb.Model.Data;
using hotelWeb.Model.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace hotelWeb.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController(IBookingService service, IRoomService roomService) : BaseController<Booking, IBookingService>(service)
    {
        private readonly IRoomService _roomService = roomService;

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new { message = "Không tìm thấy userId trong token" });
            }

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest(new { message = "UserId trong token không hợp lệ" });
            }

            var bookings = await _service.ViewHistoryBookingAsync(userId);
            if (bookings == null || !bookings.Any())
            {
                return NotFound(new { message = "Không tìm thấy booking nào cho user hiện tại" });
            }

            return Ok(bookings);
        }

        [HttpPost("{id}/complete")]
        public async Task<IActionResult> CompleteBooking(int id)
        {
            var booking = await _service.GetByIdAsync(id);
            if (booking == null)
                return NotFound(new { message = "Không tìm thấy booking" });

            var room = await _roomService.GetByIdAsync(booking.RoomId);
            if (room == null)
                return BadRequest(new { message = "Không tìm thấy phòng" });

            booking.Room = room;

            var stateMachine = new BookingStateMachine(booking);
            stateMachine.CompleteBooking();

            await _service.UpdateAsync(booking);
            await _roomService.UpdateAsync(room);

            return Ok(new
            {
                message = "Booking đã complete, phòng đã chuyển thành Empty",
                booking.Status,
                room.StatusId
            });
        }

        [HttpPost("createbooking")]
        public new async Task<IActionResult> CreateAsync([FromBody] Booking booking)
        {
            var room = await _roomService.GetByIdAsync(booking.RoomId);
            if (room == null)
            {
                return BadRequest(new { message = "Phòng không tồn tại" });
            }

            if (room.StatusId != RoomStatus.Empty)
            {
                return BadRequest(new { message = "Phòng hiện không trống" });
            }

            booking.Status = BookingStatus.Booking;
            booking.StartDate = DateOnly.FromDateTime(DateTime.Now);

            await _service.CreateAsync(booking);

            // Cập nhật trạng thái phòng -> Reserved
            room.StatusId = RoomStatus.Booking;
            await _roomService.UpdateAsync(room);

            return Ok(new
            {
                message = "Tạo booking thành công, phòng đã chuyển sang Reserved",
                booking
            });
        }
        [HttpPost("{bookingId}/service/{serviceId}")]
        public async Task<IActionResult> AddServiceToBooking(int bookingId, int serviceId)
        {
            try
            {
                await _service.AddServiceToBookingAsync(bookingId, serviceId);
                return Ok(new { message = $"Đã thêm service {serviceId} vào booking {bookingId}" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi hệ thống", detail = ex.Message });
            }
        }

    }
}
