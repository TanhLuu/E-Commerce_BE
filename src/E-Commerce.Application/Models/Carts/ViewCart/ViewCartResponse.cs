namespace E_Commerce.Application.Models.Carts.ViewCart;

public class ViewCartResponse
{
    public Guid CartId { get; set; }

    public IEnumerable<ViewCartItemResponse> Items { get; set; }
        = Enumerable.Empty<ViewCartItemResponse>();

    public decimal GrandTotal => Items.Sum(x => x.Total);
}
