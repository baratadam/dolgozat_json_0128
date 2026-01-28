var json = File.ReadAllText("autoparts_orders.json");
var data = System.Text.Json.JsonSerializer.Deserialize<Rootobject>(json);


//1  
var topOrder = data.orders
    .GroupBy(o => o.customer_id)
    .Select(g => new { CustomerId = g.Key, TotalSpent = g.Sum(o => o.total) })
    .OrderByDescending(x => x.TotalSpent)
    .FirstOrDefault();
var customerName = data.customers.First(c => c.customer_id == topOrder.CustomerId).name;
Console.WriteLine($"Legtöbbet vásároló ügyfél: {customerName}, Összeg: {topOrder.TotalSpent} Ft");


//2
var topPart = data.orders
    .SelectMany(o => o.items)
    .GroupBy(i => i.part_id)
    .Select(g => new { PartId = g.Key, TotalQuantity = g.Sum(i => i.quantity) })
    .OrderByDescending(x => x.TotalQuantity)
    .FirstOrDefault();
var partName = data.parts.First(p => p.part_id == topPart.PartId).name;
Console.WriteLine("");
Console.WriteLine($"Legtöbbet fogyott termék: {partName}, Mennyiség: {topPart.TotalQuantity} db");


//3
var paymentSummary = data.orders
    .GroupBy(o => o.payment_method)
    .Select(g => new 
    { 
        PaymentMethod = g.Key, 
        TransactionCount = g.Count(), 
        TotalValue = g.Sum(o => o.total) 
    });
Console.WriteLine("");
Console.WriteLine("Fizetési mód összesítés:");
foreach (var payment in paymentSummary)
{
    Console.WriteLine($"{payment.PaymentMethod}, Tranzakciók száma: {payment.TransactionCount}, Összes érték: {payment.TotalValue} Ft");
}


//4
var shippingSummary = data.orders
    .GroupBy(o => o.shipping_method)
    .Select(g => new
    {
        ShippingMethod = g.Key,
        TransactionCount = g.Count(),
        TotalValue = g.Sum(o => o.total)
    });
Console.WriteLine("");
Console.WriteLine("Szállítási mód összesítés:");
foreach (var shipping in shippingSummary)
{
    Console.WriteLine($"{shipping.ShippingMethod}, Tranzakciók száma: {shipping.TransactionCount}, Összes érték: {shipping.TotalValue} Ft");
}




public class Rootobject
{
    public DateTime export_date { get; set; }
    public string shop_name { get; set; }
    public Customer[] customers { get; set; }
    public Part[] parts { get; set; }
    public Order[] orders { get; set; }
    public Summary summary { get; set; }
}

public class Summary
{
    public int total_orders { get; set; }
    public int total_customers { get; set; }
    public int total_part_types { get; set; }
    public int total_revenue { get; set; }
}

public class Customer
{
    public int customer_id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string address { get; set; }
}

public class Part
{
    public int part_id { get; set; }
    public string name { get; set; }
    public string manufacturer { get; set; }
    public string sku { get; set; }
    public string category { get; set; }
    public int unit_price { get; set; }
    public int in_stock { get; set; }
}

public class Order
{
    public int order_id { get; set; }
    public int customer_id { get; set; }
    public DateTime order_date { get; set; }
    public string status { get; set; }
    public string shipping_method { get; set; }
    public string payment_method { get; set; }
    public string notes { get; set; }
    public Item[] items { get; set; }
    public int subtotal { get; set; }
    public int shipping_cost { get; set; }
    public int total { get; set; }
}

public class Item
{
    public int part_id { get; set; }
    public int quantity { get; set; }
    public int unit_price { get; set; }
    public int total { get; set; }
}
