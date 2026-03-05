using Microsoft.EntityFrameworkCore;
using MindVault.Domain.Entities;
using MindVault.Domain.Interfaces;
using MindVault.Infrastructure.Data;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Infrastructure.Repositories
{
    public class MemoryRepository : GenericRepository<MemoryItem>, IMemoryRepository
    {
        public MemoryRepository(AppDbContext appDbContext) : base(appDbContext) { }

        public async Task<List<(MemoryItem Item, double Similarity)>> SearchAsync(float[] queryVector, double minRelevance = 0.7)
        {
            var qVector = new Vector(queryVector);

            var results = await _appDbContext.Memories
                    // 1. ÖNCE FİLTRE: Vektörü olmayan (null) kayıtları hesaplamaya bile sokma!
                    .Where(x => x.Embedding != null)
                    .Select(x => new
                    {
                        Item = x,
                        Similarity = 1 - x.Embedding!.CosineDistance(qVector)  // ← Değişen tek satır
                    })
                    .Where(x => x.Similarity >= minRelevance)
                    .OrderByDescending(x => x.Similarity)
                    .Take(5)
                    .ToListAsync();

            return results.Select(x => (x.Item, x.Similarity)).ToList();
        }
    }
}
