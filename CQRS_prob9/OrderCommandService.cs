using CQRS_prob9.Data;
using CQRS_prob9.Model;

public class OrderCommandService
{
    private readonly WriteDbContext _writeDb;
    private readonly ReadDbContext _readDb;

    public OrderCommandService(WriteDbContext writeDb, ReadDbContext readDb)
    {
        _writeDb = writeDb;
        _readDb = readDb;
    }

    public async Task<string> PlaceOrderAsync(List<string> items, decimal total)
    {
        var order = new Order
        {
            Items = string.Join(",", items),
            Total = total
        };

        // Save in Write DB
        _writeDb.Orders.Add(order);
        await _writeDb.SaveChangesAsync();

        // Save in Read DB (replication demo)
        var readOrder = new Order
        {
            Items = order.Items,
            Total = order.Total
        };

        _readDb.Orders.Add(readOrder);
        await _readDb.SaveChangesAsync();


        return "Order placed successfully!";
    }
}
