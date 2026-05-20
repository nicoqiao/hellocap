using DotNetCore.CAP;
using HelloCap.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelloCap.Order.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderDbContext _db;
        private readonly ICapPublisher _capBus;

        public OrderController(OrderDbContext db, ICapPublisher capBus)
        {
            _db = db;
            _capBus = capBus;
        }

        [HttpGet("create")]
        public IActionResult Create(int productId)
        {
            using var tran = _db.Database.BeginTransaction(_capBus, autoCommit: true);
            
            var model = GetOrder(productId);
            
            var order = new OrderModel
            {
                ProductId = productId,
                ProductName = model.ProductName,
                Count = 1,
                Price = model.Price,
                PaymentMethod = model.PaymentMethod
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            _capBus.Publish("order.create", order);

            return Ok("order created");
        }

        private OrderModel GetOrder(int productId)
        {
            var list = new List<OrderModel>
            {
                new OrderModel
                {
                    ProductId = 1,
                    ProductName = "iPhone 17 Pro Max",
                    Price = 9999,
                    PaymentMethod = "WechatPay"
                },
                new OrderModel
                {
                    ProductId = 2,
                    ProductName = "Pixel 8",
                    Price = 1800,
                    PaymentMethod = "Alipay"
                },
                new OrderModel
                {
                    ProductId = 3,
                    ProductName = "Sansung Galaxy S26",
                    Price = 5999,
                    PaymentMethod = "UnionPay"
                }
            };
            return list.First(x => x.ProductId == productId);
        }
    }
}