namespace E_Commerce.Application.Models.ProductImage.ViewProductImage;

public class ProductImageResponse
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = null!;
    public bool IsPrimary { get; set; }
}
