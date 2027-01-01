using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;

namespace ShopSphere.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetAsync(int lowStockThreshold);
    }
}
