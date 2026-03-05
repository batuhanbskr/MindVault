using MindVault.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : EntityBase
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        // Filtreleyerek getir (Örn: x => x.SourceType == SourceType.Pdf)
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        Task AddAsync(T entity);

        Task DeleteAsync(Guid id);
    }
}
