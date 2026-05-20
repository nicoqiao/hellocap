using DotNetCore.CAP;
using HelloCap.Models;

namespace HelloCap.Payment
{
    public class PaymentSubscriber : ICapSubscribe
    {
        private readonly PaymentDbContext _db;

        public PaymentSubscriber(PaymentDbContext db)
        {
            _db = db;
        }

        [CapSubscribe("order.create")]
        public void SavePayment(OrderModel order)
        {
            Console.WriteLine("CAP message received");

            var payment = new PaymentModel
            {
                OrderId = order.Id,
                PaymentMethod = order.PaymentMethod
            };

            _db.Payments.Add(payment);
            _db.SaveChanges();
        }
    }
}