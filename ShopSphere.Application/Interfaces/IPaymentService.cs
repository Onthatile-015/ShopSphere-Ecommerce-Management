using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;

namespace ShopSphere.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> PayAsync(int userId, PayOrderDto dto);
        Task<PaymentDto?> GetByOrderAsync(int orderId, int userId, bool isAdmin);
    }
}
