using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Enums;
using ShopSphere.Infrastructure.Data;

namespace ShopSphere.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;

        public DashboardService(AppDbContext db) => _db = db;

        public async Task<DashboardDto> GetAsync(int lowStockThreshold)
        {
            var dashboard = new DashboardDto
            {
                TotalRevenue = await _db.Payments
                    .Where(p => p.Status == "Completed")
                    .SumAsync(p => p.Amount),

                TotalOrders = await _db.Orders.CountAsync(),
                TotalCustomers = await _db.Users.CountAsync(u => u.Role == UserRole.Customer),
                ActiveProducts = await _db.Products.CountAsync(p => p.IsActive)
            };

            // Orders by status, including statuses with zero orders
            var counts = await _db.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            dashboard.OrdersByStatus = Enum.GetValues<OrderStatus>()
                .Select(s => new StatusCountDto
                {
                    Status = s.ToString(),
                    Count = counts.FirstOrDefault(c => c.Status == s)?.Count ?? 0
                })
                .ToList();

            // Top 5 products by units sold (cancelled orders excluded)
            dashboard.TopProducts = await _db.OrderItems
                .Where(i => i.Order.Status != OrderStatus.Cancelled)
                .GroupBy(i => new { i.ProductId, i.Product.Name })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    Name = g.Key.Name,
                    UnitsSold = g.Sum(i => i.Quantity),
                    Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
                })
                .OrderByDescending(t => t.UnitsSold)
                .Take(5)
                .ToListAsync();

            // Low stock
            dashboard.LowStockProducts = await _db.Products
                .Where(p => p.IsActive && p.StockQuantity <= lowStockThreshold)
                .OrderBy(p => p.StockQuantity)
                .Take(10)
                .Select(p => new LowStockDto
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    StockQuantity = p.StockQuantity
                })
                .ToListAsync();

            // Revenue for the last 7 days, filling in days with no sales
            var start = DateTime.UtcNow.Date.AddDays(-6);

            var daily = await _db.Payments
                .Where(p => p.Status == "Completed" && p.PaidAt != null && p.PaidAt >= start)
                .GroupBy(p => p.PaidAt!.Value.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(p => p.Amount) })
                .ToListAsync();

            dashboard.RevenueLast7Days = Enumerable.Range(0, 7)
                .Select(i => start.AddDays(i))
                .Select(d => new DailyRevenueDto
                {
                    Date = d,
                    Revenue = daily.FirstOrDefault(x => x.Date == d)?.Revenue ?? 0
                })
                .ToList();

            return dashboard;
        }
    }
}
