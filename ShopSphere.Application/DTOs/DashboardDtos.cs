using System;
using System.Collections.Generic;
using System.Text;

namespace ShopSphere.Application.DTOs
{
    public class StatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TopProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class LowStockDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
    }

    public class DailyRevenueDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
    }

    public class DashboardDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveProducts { get; set; }
        public List<StatusCountDto> OrdersByStatus { get; set; } = new();
        public List<TopProductDto> TopProducts { get; set; } = new();
        public List<LowStockDto> LowStockProducts { get; set; } = new();
        public List<DailyRevenueDto> RevenueLast7Days { get; set; } = new();
    }
}
