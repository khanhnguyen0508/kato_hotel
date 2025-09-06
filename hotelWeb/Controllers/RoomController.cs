using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Controllers.Base;
using hotelWeb.Model.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelWeb.Controllers
{
    [Authorize(Roles = "Manager")]
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController(IRoomService service) : BaseController<Room, IRoomService>(service)
    {
        [AllowAnonymous]
        [HttpGet]
        public override async Task<IActionResult> GetAll()
        {
            return await base.GetAll();
        }
    }
}
