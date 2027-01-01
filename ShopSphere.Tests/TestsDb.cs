using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Domain.Entities;
using ShopSphere.Infrastructure.Data;

namespace ShopSphere.Tests
{
    internal class TestsDb : IDisposable
    {
        private readonly SqliteConnection _connection;
        public AppDbContext Context { get; }

        public TestsDb()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();
        }

        public User AddUser(string email = "customer@test.com")
        {
            var user = new User { FullName = "Test Customer", Email = email, PasswordHash = "x" };
            Context.Users.Add(user);
            Context.SaveChanges();
            return user;
        }

        public Product AddProduct(string name, decimal price, int stock)
        {
            var category = new Category { Name = "Test Category" };
            var product = new Product { Name = name, Price = price, StockQuantity = stock, Category = category };
            Context.Products.Add(product);
            Context.SaveChanges();
            return product;
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
