using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Entities;
using ShopSphere.Domain.Enums;
using ShopSphere.Infrastructure.Data;
using ShopSphere.Application.Exceptions;

namespace ShopSphere.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private static readonly string[] AllowedMethods = { "Card", "EFT", "CashOnDelivery" };

        private readonly AppDbContext _db;

        public PaymentService(AppDbContext db) => _db = db;

        public async Task<PaymentDto> PayAsync(int userId, PayOrderDto dto)
        {
            var method = AllowedMethods.FirstOrDefault(m =>
                m.Equals(dto.Method.Trim(), StringComparison.OrdinalIgnoreCase));

            if (method is null)
                throw new BusinessRuleException(
                    $"Invalid payment method. Use one of: {string.Join(", ", AllowedMethods)}.");

            var order = await _db.Orders
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.UserId == userId);

            if (order is null)
                throw new BusinessRuleException("Order not found.");

            if (order.Status != OrderStatus.Pending)
                throw new BusinessRuleException($"Only pending orders can be paid. This order is {order.Status}.");

            if (order.Payment is not null)
                throw new BusinessRuleException("This order has already been paid.");

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                Method = method,
                Status = "Completed",
                PaidAt = DateTime.UtcNow
            };

            order.Status = OrderStatus.Paid;
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();

            return ToDto(payment);
        }

        public async Task<PaymentDto?> GetByOrderAsync(int orderId, int userId, bool isAdmin)
        {
            var payment = await _db.Payments
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.OrderId == orderId && (isAdmin || p.Order.UserId == userId));

            return payment is null ? null : ToDto(payment);
        }

        private static PaymentDto ToDto(Payment p) => new()
        {
            Id = p.Id,
            OrderId = p.OrderId,
            Amount = p.Amount,
            Method = p.Method,
            Status = p.Status,
            PaidAt = p.PaidAt
        };
    }
}
