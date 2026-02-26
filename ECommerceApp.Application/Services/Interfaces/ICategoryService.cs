using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.DTOs.Category;
using ECommerceApp.Application.DTOs.Product;

namespace ECommerceApp.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<GetCategory>> GetAllAsync();

        Task<GetCategory> GetByIdAsync(Guid id);

        Task<ServiceResponse> AddAsync(CreateCategory category);

        Task<ServiceResponse> UpdateAsync(UpdateCategory category);

        Task<ServiceResponse> DeleteAsync(Guid id);

        Task<IEnumerable<GetProduct>> GetProductsByCategory(Guid categoryId);
    }
}
