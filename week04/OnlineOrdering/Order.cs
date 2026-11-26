using System.Collections.Generic;
public class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;
    public Order(Customer customer) { _customer = customer; }
    public void AddProduct(Product product) { _products.Add(product); }
    public decimal GetTotalCost()
    {
        decimal total = 0;
        foreach (Product product in _products) { total += product.GetTotalCost(); }
        return total + (_customer.IsInUSA() ? 5m : 35m);
    }
    public string GetPackingLabel()
    {
        string label = "";
        foreach (Product product in _products) { label += product.GetProductInfo() + "\n"; }
        return label;
    }
    public string GetShippingLabel() { return _customer.GetName() + "\n" + _customer.GetAddressInfo(); }
}
