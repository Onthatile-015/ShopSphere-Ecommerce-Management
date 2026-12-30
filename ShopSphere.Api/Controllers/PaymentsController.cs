using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;

namespace ShopSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service) => _service = service;

        private int CurrentUserId => int.Parse(User.FindFirst("sub")!.Value);

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> Pay(PayOrderDto dto)
        {
            try
            {
                var payment = await _service.PayAsync(CurrentUserId, dto);
                return StatusCode(201, payment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("order/{orderId:int}")]
        public async Task<ActionResult<PaymentDto>> GetByOrder(int orderId)
        {
            var payment = await _service.GetByOrderAsync(orderId, CurrentUserId, User.IsInRole("Admin"));
            return payment is null ? NotFound() : Ok(payment);
        }
    }

}

