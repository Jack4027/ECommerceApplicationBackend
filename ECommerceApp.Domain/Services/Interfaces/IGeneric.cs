using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Domain.Services.Interfaces
{
    public interface IGeneric<TEntity> where TEntity : class
    {
        Task <int> AddAsync(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<TEntity> GetByIdAsync(Guid id);

        Task<int> UpdateAsync(TEntity entity);

        Task<int> DeleteAsync(Guid id);
    }
}
