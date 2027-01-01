using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Entities;
using ShopSphere.Domain.Enums;
using ShopSphere.Infrastructure.Data;
using ShopSphere.Application.Exceptions;

namespace ShopSphere.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;

        public OrderService(AppDbContext db) => _db = db;

        private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
        {
            [OrderStatus.Pending] = new[] { OrderStatus.Paid, OrderStatus.Cancelled },
            [OrderStatus.Paid] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
            [OrderStatus.Shipped] = new[] { OrderStatus.Delivered },
            [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
            [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
        };

        private static readonly Expression<Func<Order, OrderDto>> ToDto = o => new OrderDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status,
            TotalAmount = o.TotalAmount,
            ShippingAddress = o.ShippingAddress,
            CustomerName = o.User.FullName,
            CustomerEmail = o.User.Email,
            Items = o.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        public async Task<OrderDto> PlaceOrderAsync(int userId, PlaceOrderDto dto)
        {
            var requested = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var ids = requested.Select(r => r.ProductId).ToList();
            var products = await _db.Products
                .Where(p => ids.Contains(p.Id) && p.IsActive)
                .ToListAsync();

            if (products.Count != ids.Count)
                throw new BusinessRuleException("One or more products are unavailable.");

            await using var tx = await _db.Database.BeginTransactionAsync();

            var order = new Order
            {
                UserId = userId,
                ShippingAddress = dto.ShippingAddress.Trim()
            };

            foreach (var r in requested)
            {
                var product = products.First(p => p.Id == r.ProductId);

                if (product.StockQuantity < r.Quantity)
                    throw new BusinessRuleException(
                        $"Not enough stock for '{product.Name}'. Available: {product.StockQuantity}.");

                product.StockQuantity -= r.Quantity;
                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = r.Quantity,
                    UnitPrice = product.Price
                });
            }

            order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            foreach (var item in order.Items)
            {
                _db.StockMovements.Add(new StockMovement
                {
                    ProductId = item.ProductId,
                    Change = -item.Quantity,
                    Reason = $"Order #{order.Id}"
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return (await GetByIdAsync(order.Id, userId, true))!;
        }

        public async Task<List<OrderDto>> GetMyOrdersAsync(int userId) =>
            await _db.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(ToDto)
                .ToListAsync();

        public async Task<OrderDto?> GetByIdAsync(int id, int userId, bool isAdmin) =>
            await _db.Orders
                .Where(o => o.Id == id && (isAdmin || o.UserId == userId))
                .Select(ToDto)
                .FirstOrDefaultAsync();

        public async Task<List<OrderDto>> GetAllAsync(OrderStatus? status)
        {
            var query = _db.Orders.AsQueryable();

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            return await query
                .OrderByDescending(o => o.OrderDate)
                .Select(ToDto)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(int id, OrderStatus newStatus)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order is null) return false;

            if (!AllowedTransitions[order.Status].Contains(newStatus))
                throw new BusinessRuleException(
                    $"Cannot change an order from {order.Status} to {newStatus}.");

            if (newStatus == OrderStatus.Cancelled)
            {
                var ids = order.Items.Select(i => i.ProductId).ToList();
                var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToListAsync();

                foreach (var item in order.Items)
                {
                    products.First(p => p.Id == item.ProductId).StockQuantity += item.Quantity;
                    _db.StockMovements.Add(new StockMovement
                    {
                        ProductId = item.ProductId,
                        Change = item.Quantity,
                        Reason = $"Order #{order.Id} cancelled"
                    });
                }
            }

            order.Status = newStatus;
            await _db.SaveChangesAsync();
            return true;
        }

    }
}
