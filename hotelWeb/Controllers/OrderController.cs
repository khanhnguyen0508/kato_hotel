using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Controllers.Base;
using hotelWeb.Model.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelWeb.Controllers
{
    [Authorize(Roles = "Manager,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService service) : BaseController<Order, IOrderService>(service)
    {
        [HttpPost("createbybooking/{bookingId}")]
        public async Task<IActionResult> CreateOrder(int bookingId)
        {
            try
            {
                var order = await service.CreateOrderAsync(bookingId);

                return Ok(new
                {
                    message = "Tạo Order thành công",
                    data = order
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Tạo Order thất bại",
                    error = ex.Message
                });
            }
        }
    }
}
