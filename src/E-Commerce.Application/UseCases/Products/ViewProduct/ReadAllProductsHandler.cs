using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Products.ViewProduct;

namespace E_Commerce.Application.UseCases.Products.ViewProduct;

public class ReadAllProductsHandler
    : IRequestHandler<ReadAllProductsQuery, object>
{
    private readonly IProductRepository _repo;

    public ReadAllProductsHandler(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<object> Handle(ReadAllProductsQuery request, CancellationToken ct)
    {
        // =====================================================
        // ADMIN / STAFF
        // =====================================================
        if (request.Role is "Admin" or "Staff")
        {
            var products = await _repo.GetAllAsync();

            return products.Select(p => new ProductAdminListResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category.Name,
                IsActive = p.IsActive
            });
        }

        // =====================================================
        // CUSTOMER
        // =====================================================
        var activeProducts = await _repo.GetAllActiveAsync();

        return activeProducts.Select(p => new ProductCustomerListResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Stock = p.Stock,
            CategoryName = p.Category.Name
        });
    }
}
