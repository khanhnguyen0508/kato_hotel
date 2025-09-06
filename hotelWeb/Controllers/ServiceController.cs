using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Controllers.Base;
using hotelWeb.Model.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace hotelWeb.Controllers
{
    [Authorize(Roles = "Manager,Customer,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController(IServiceService service) : BaseController<Service, IServiceService>(service)
    {
        [AllowAnonymous]
        [HttpGet]
        public override async Task<IActionResult> GetAll()
        {
            return await base.GetAll();
        }
    }
}
