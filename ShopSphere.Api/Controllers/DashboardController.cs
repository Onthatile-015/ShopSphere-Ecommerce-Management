using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
namespace ShopSphere.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> Get([FromQuery] int lowStockThreshold = 5) =>
            Ok(await _service.GetAsync(Math.Clamp(lowStockThreshold, 0, 1000)));

    }
}
