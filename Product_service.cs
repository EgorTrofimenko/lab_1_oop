using System;

namespace work.Models

{
    public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Code { get; set; }

    public Product(string code, string name, decimal price, int quantity)
    {
        Code = code;
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}
    }