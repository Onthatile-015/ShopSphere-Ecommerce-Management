using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Exceptions;
using ShopSphere.Application.Settings;
using ShopSphere.Domain.Enums;
using ShopSphere.Infrastructure.Services;

namespace ShopSphere.Tests
{
    public class PaymentAndAuthTests
    {
        private static JwtSettings Jwt() => new()
        {
            Key = new string('k', 48),
            Issuer = "ShopSphere",
            Audience = "ShopSphereClient",
            ExpiryMinutes = 60
        };

        [Fact]
        public async Task Pay_MarksOrderPaid_AndSecondPaymentIsRejected()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var product = db.AddProduct("Sneakers", 800m, 5);
            var orders = new OrderService(db.Context);
            var payments = new PaymentService(db.Context);

            var order = await orders.PlaceOrderAsync(user.Id, new PlaceOrderDto
            {
                ShippingAddress = "1 Test Street",
                Items = new List<OrderItemRequestDto> { new() { ProductId = product.Id, Quantity = 1 } }
            });

            var payment = await payments.PayAsync(user.Id, new PayOrderDto { OrderId = order.Id, Method = "card" });

            Assert.Equal(800m, payment.Amount);
            Assert.Equal("Card", payment.Method);
            var updated = await orders.GetByIdAsync(order.Id, user.Id, isAdmin: false);
            Assert.Equal(OrderStatus.Paid, updated!.Status);

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                payments.PayAsync(user.Id, new PayOrderDto { OrderId = order.Id, Method = "Card" }));
        }

        [Fact]
        public async Task Pay_WithInvalidMethod_Throws()
        {
            using var db = new TestsDb();
            var user = db.AddUser();
            var payments = new PaymentService(db.Context);

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                payments.PayAsync(user.Id, new PayOrderDto { OrderId = 1, Method = "Bitcoin" }));
        }

        [Fact]
        public async Task Register_HashesPassword_AndAssignsCustomerRole()
        {
            using var db = new TestsDb();
            var auth = new AuthService(db.Context, Jwt());

            var result = await auth.RegisterAsync(new RegisterDto
            {
                FullName = "New Customer",
                Email = "New@Test.com",
                Password = "Password123"
            });

            Assert.Equal("Customer", result.Role);
            Assert.False(string.IsNullOrWhiteSpace(result.Token));

            var stored = db.Context.Users.Single();
            Assert.Equal("new@test.com", stored.Email);
            Assert.NotEqual("Password123", stored.PasswordHash);
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_Throws()
        {
            using var db = new TestsDb();
            var auth = new AuthService(db.Context, Jwt());
            var dto = new RegisterDto { FullName = "A", Email = "dup@test.com", Password = "Password123" };

            await auth.RegisterAsync(dto);

            await Assert.ThrowsAsync<BusinessRuleException>(() => auth.RegisterAsync(dto));
        }

        [Fact]
        public async Task Login_WithWrongPassword_ReturnsNull()
        {
            using var db = new TestsDb();
            var auth = new AuthService(db.Context, Jwt());
            await auth.RegisterAsync(new RegisterDto { FullName = "A", Email = "a@test.com", Password = "Password123" });

            var result = await auth.LoginAsync(new LoginDto { Email = "a@test.com", Password = "WrongPassword" });

            Assert.Null(result);
        }
    }
}
