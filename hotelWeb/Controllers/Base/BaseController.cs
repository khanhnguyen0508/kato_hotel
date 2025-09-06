using hotelWeb.BusinessLogic.Generic;
using Microsoft.AspNetCore.Mvc;

namespace hotelWeb.Controllers.Base
{
    [ApiController]
    [Route("api/[controller")]
    public abstract class BaseController<TEnity, TService> : ControllerBase
        where TService : IGenericService<TEnity>
        where TEnity : class
    {
        protected readonly TService _service;
        protected BaseController(TService service)
        {
            _service = service;
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            return Ok(data);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateAsync(TEnity entity)
        {
            await _service.CreateAsync(entity);
            return Ok("Thêm thành công");
        }

        [HttpPost("{id}")]
        public virtual async Task<IActionResult> UpdateAsync(TEnity enity)
        {
            await _service.UpdateAsync(enity);
            return Ok("2");
        }

        [HttpPost("delete/{id}")]
        public virtual async Task DeleteAsync(int id)
        {
            await _service.DeleteAsync(id);
        }
    }
}
