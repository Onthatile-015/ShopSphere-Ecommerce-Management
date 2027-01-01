using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Exceptions;
using ShopSphere.Domain.Enums;
using ShopSphere.Infrastructure.Services;

namespace ShopSphere.Tests
{
    public class OrderServiceTests
    {
        private static PlaceOrderDto Order(int productId, int quantity) => new()
        {
            ShippingAddress = "12 Main Road, Johannesburg",
            Items = new List<OrderItemRequestDto> { new() { ProductId = productId, Quantity = quantity } }
        };

        [Fact]
        public async Task PlaceOrder_ReducesStock_UsesDatabasePrice_AndLogsMovement()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var product = db.AddProduct("Tee", 250m, 10);
            var service = new OrderService(db.Context);

            var order = await service.PlaceOrderAsync(user.Id, Order(product.Id, 3));

            Assert.Equal(750m, order.TotalAmount);
            Assert.Equal(OrderStatus.Pending, order.Status);

            var stock = await db.Context.Products.AsNoTracking()
                .Where(p => p.Id == product.Id).Select(p => p.StockQuantity).SingleAsync();
            Assert.Equal(7, stock);

            var movement = await db.Context.StockMovements.AsNoTracking().SingleAsync();
            Assert.Equal(-3, movement.Change);
        }

        [Fact]
        public async Task PlaceOrder_WithInsufficientStock_ThrowsAndKeepsStock()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var product = db.AddProduct("Hoodie", 450m, 2);
            var service = new OrderService(db.Context);

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                service.PlaceOrderAsync(user.Id, Order(product.Id, 5)));

            var stock = await db.Context.Products.AsNoTracking()
                .Where(p => p.Id == product.Id).Select(p => p.StockQuantity).SingleAsync();
            Assert.Equal(2, stock);
            Assert.Empty(await db.Context.Orders.ToListAsync());
        }

        [Fact]
        public async Task UpdateStatus_WithInvalidJump_Throws()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var product = db.AddProduct("Cap", 180m, 10);
            var service = new OrderService(db.Context);
            var order = await service.PlaceOrderAsync(user.Id, Order(product.Id, 1));

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                service.UpdateStatusAsync(order.Id, OrderStatus.Delivered));
        }

        [Fact]
        public async Task CancelOrder_RestoresStock()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var product = db.AddProduct("Jeans", 500m, 10);
            var service = new OrderService(db.Context);
            var order = await service.PlaceOrderAsync(user.Id, Order(product.Id, 4));

            var updated = await service.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);

            Assert.True(updated);
            var stock = await db.Context.Products.AsNoTracking()
                .Where(p => p.Id == product.Id).Select(p => p.StockQuantity).SingleAsync();
            Assert.Equal(10, stock);
        }

        [Fact]
        public async Task GetById_AsAnotherCustomer_ReturnsNull()
        {
            using var db = new TestsDb();
            var owner = db.AddUser("owner@test.com");
            var other = db.AddUser("other@test.com");
            var product = db.AddProduct("Jacket", 650m, 5);
            var service = new OrderService(db.Context);
            var order = await service.PlaceOrderAsync(owner.Id, Order(product.Id, 1));

            var result = await service.GetByIdAsync(order.Id, other.Id, isAdmin: false);

            Assert.Null(result);
        }
    }
}
