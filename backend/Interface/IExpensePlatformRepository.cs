using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models.DTO;

namespace backend.Interface
{
    public interface IExpensePlatformRepository
    {
        public Task<bool> CreatePlatformAsync(UpdateExpensePlatformDTO platformDTO, Guid userId);
        public Task<List<ExpensePlatformDTO>> GetAllExpensePlatforms();
        public Task<List<ExpensePlatformDTO>> GetAllUserPlatforms(Guid userId);
        public Task<bool> UpdatePlatformAsync(UpdateExpensePlatformDTO platformDTO, Guid userId, Guid platformId);
        public Task<bool> DeltePlatformAsync(Guid userId, Guid platformId);

    }
}