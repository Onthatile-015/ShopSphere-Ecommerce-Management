using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Enums;

namespace ShopSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service) => _service = service;

        private int CurrentUserId => int.Parse(User.FindFirst("sub")!.Value);

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Place(PlaceOrderDto dto)
        {
            try
            {
                var order = await _service.PlaceOrderAsync(CurrentUserId, dto);
                return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<OrderDto>>> GetMine() =>
            Ok(await _service.GetMyOrdersAsync(CurrentUserId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _service.GetByIdAsync(id, CurrentUserId, User.IsInRole("Admin"));
            return order is null ? NotFound() : Ok(order);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] OrderStatus? status) =>
            Ok(await _service.GetAllAsync(status));

        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
        {
            try
            {
                return await _service.UpdateStatusAsync(id, dto.Status) ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
