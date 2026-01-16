namespace E_Commerce.Application.Models.ProductImage.CreateProductImage;

public class CreateProductImageRequest
{
    public Guid ProductId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public bool IsPrimary { get; set; }
}
