namespace E_Commerce.Application.Models.Products.ViewProduct;

public class ProductAdminListResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string CategoryName { get; set; } = null!;
    public bool IsActive { get; set; }
}
