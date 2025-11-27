using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories
{
    public interface IGenericRepository <Type> where Type : BaseEntity
    {
        Task AddAsync(Type entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Type entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Type?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}