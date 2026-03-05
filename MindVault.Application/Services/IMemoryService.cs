using MindVault.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Application.Services
{
    public interface IMemoryService
    {
        Task<Guid> SaveMemoryAsync(CreateMemoryDto input);
        Task<List<MemoryResultDto>> SearchAsync(SearchQueryDto query);
        Task<string> AskQuestionAsync(AskQueryDto query);
    }
}
