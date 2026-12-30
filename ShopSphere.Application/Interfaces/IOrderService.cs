using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;
using ShopSphere.Domain.Enums;

namespace ShopSphere.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> PlaceOrderAsync(int userId, PlaceOrderDto dto);
        Task<List<OrderDto>> GetMyOrdersAsync(int userId);
        Task<OrderDto?> GetByIdAsync(int id, int userId, bool isAdmin);
        Task<List<OrderDto>> GetAllAsync(OrderStatus? status);
        Task<bool> UpdateStatusAsync(int id, OrderStatus newStatus);
    }
}
