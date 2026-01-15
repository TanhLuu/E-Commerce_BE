using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Products.DeleteProduct;

public class HardDeleteProductHandler
    : IRequestHandler<HardDeleteProductCommand>
{
    private readonly IProductRepository _repo;

    public HardDeleteProductHandler(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(HardDeleteProductCommand request, CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product không tồn tại");

        _repo.Remove(product);
        await _repo.SaveChangesAsync();
    }
}
