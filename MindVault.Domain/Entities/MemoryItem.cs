using MindVault.Domain.Common;
using MindVault.Domain.Enums;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Domain.Entities
{
    public class MemoryItem : EntityBase
    {
        public string Content { get; private set; }
        public Vector? Embedding { get; private set; }
        public MemorySourceType SourceType { get; private set; }
        public string? ReferenceUrl { get; private set; }

        public MemoryItem(string content, MemorySourceType sourceType, string? referenceUrl = null)
        {
            if (string.IsNullOrEmpty(content)) throw new ArgumentNullException(nameof(content), "İçerik boş olamaz");

            Content = content;
            SourceType = sourceType;
            ReferenceUrl = referenceUrl;
        }

        public void SetEmbedding(float[] embedding)
        {
            if (embedding == null || embedding.Length == 0)
            {
                throw new ArgumentException("Vektör verisi(embedding) boş olamaz", nameof(embedding));
            }

            Embedding = new Vector(embedding);
        }
    }
}
