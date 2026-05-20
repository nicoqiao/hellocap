using DotNetCore.CAP;
using HelloCap.Models;

namespace HelloCap.Stock
{
    public class StockSubscriber : ICapSubscribe
    {
        private readonly StockDbContext _db;

        public StockSubscriber(StockDbContext db)
        {
            _db = db;
        }

        [CapSubscribe("order.create")]
        public void ReduceStock(OrderModel order)
        {
            // throw new DataException("failed");
            Console.WriteLine("CAP message received");
            
            var stock = _db.Stocks.FirstOrDefault(x => x.ProductId == order.ProductId);

            if (stock != null)
            {
                stock.Count -= order.Count;
                _db.SaveChanges();
            }
        }
    }
}