using MindVault.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Domain.Interfaces
{
    public interface IMemoryRepository : IGenericRepository<MemoryItem>
    {
        Task<List<(MemoryItem Item, double Similarity)>> SearchAsync(float[] queryVector, double minRelevance = 0.7);
    }
}
