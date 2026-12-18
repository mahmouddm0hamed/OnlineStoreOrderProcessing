using OnlineStoreOrderProcessing;


List<Product> catalog = new()
{
    new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
    new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
    new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
    new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
    new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
    new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
    new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
    new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
    new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
    new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
};
#region Search
var electronicsProducts = SearchProducts(catalog, p => p.Category == "Electronics");
Console.WriteLine("---Electronics---");
foreach (var product in electronicsProducts)
    Console.WriteLine($"{product.Name} - ${product.Price} (Stock:{product.Stock})");

Console.WriteLine("---Under 50$---");
var underFifty = SearchProducts(catalog, p => p.Price < 50);
foreach (var product in underFifty)
    Console.WriteLine($"{product.Name} - ${product.Price} (Stock:{product.Stock})");
Console.WriteLine("---In Stock---");

var inStock = SearchProducts(catalog, p => p.Stock > 0);
foreach (var product in inStock)
    Console.WriteLine($"{product.Name} - ${product.Price} (Stock:{product.Stock})");
Console.WriteLine("---Clothing Under 100$---");

var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
foreach (var product in clothingUnder100)
    Console.WriteLine($"{product.Name} - ${product.Price} (Stock:{product.Stock})");

#endregion
#region Report
Console.WriteLine("----Short Report----");
PrintReport(catalog, delegate (Product p)
{

    Console.WriteLine($"{p.Name} - ${p.Price}");
});
Console.WriteLine("----Detailed Report----");

PrintReport(catalog, delegate (Product p)
{

    Console.WriteLine($"[{p.Category}] {p.Name} | Price:${p.Price} | Stock : {p.Stock}");
});
#endregion
#region Transform
var summaryList = TransformProducts(catalog, delegate (Product p)
{

    return $"{p.Name} (${p.Price})";

});
Console.WriteLine("----Summary List----");

foreach (var item in summaryList)
{
    Console.WriteLine(  item );
}
var priceLabel = TransformProducts(catalog, delegate (Product p)
{
    if (p.Price > 100)
    {
        return $"{p.Name}: Expensive!";
    }
    return $"{p.Name}: Affordable";

});
Console.WriteLine("----Price Label----");
foreach (var item in priceLabel)
{
    Console.WriteLine(item);
}
#endregion
#region FilterProducts
Console.WriteLine("----Low Stock Alert----");
List<Product>  filter =   FilterProducts(catalog, p => p.Stock < 20);
foreach (var item in filter)
{
    Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");
}
#endregion


List<Product> SearchProducts(List<Product> list, Func<Product, bool> filter) {

    List<Product> result = new List<Product>();

    foreach (var item in list)
    {
        if (filter(item)) result.Add(item);

    }

    return result; }

void PrintReport(List<Product>List , Action<Product> action){
    
    foreach(var p in List)
    {

        action(p);
           

    }
}
   List <String> TransformProducts(List<Product> list , Func<Product,string> fun)
{
    List<String> result = new List<String>();
    foreach (var item in list)
    {
       result.Add( fun(item));


    }
    return result;
}


List<Product> FilterProducts(List<Product> list , Predicate <Product> predicate)
{
    List<Product> result = new List<Product>();

    foreach (var item in list) 
    { 
        if (predicate(item))
        {
            result.Add(item);
        }
    
    }
    return result;
}