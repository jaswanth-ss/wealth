using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Data;
using backend.Interface;
using backend.Models.Domain;
using backend.Models.DTO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace backend.Service
{
    public class ExpensePlatformRepository : IExpensePlatformRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly Guid adminGuid;
        public ExpensePlatformRepository(AppDbContext context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            adminGuid = Guid.Parse(configuration["AdminId"]!);
        }
        public async Task<bool> CreatePlatformAsync(UpdateExpensePlatformDTO platformDTO, Guid userId)
        {
            var platforms = await _context.ExpensePlatforms.FirstOrDefaultAsync(x => x.Name == platformDTO.Name);
            if(platforms != null)
            {
                return false;
            }

            platforms = _mapper.Map<ExpensePlatformModel>(platformDTO);
            platforms.CreatedAt = DateTime.Now;
            platforms.UpdatedAt = DateTime.Now;
            if(userId == adminGuid)
            {
                platforms.UserId = adminGuid;
                platforms.IsSystem = true;
            }
            else
            {
                platforms.UserId = userId; 
                platforms.IsSystem = false;
            }

            platforms.Id = new Guid();
            await _context.ExpensePlatforms.AddAsync(platforms);
            var isAdded = await _context.SaveChangesAsync();
            return isAdded > 0;
        }

        public async Task<List<ExpensePlatformDTO>> GetAllExpensePlatforms()
        {
            var platforms = await _context.ExpensePlatforms.Where(x => x.IsActive == true).ToListAsync();
            var platformsDTO = _mapper.Map<List<ExpensePlatformDTO>>(platforms);
            return platformsDTO;
        }

        public async Task<List<ExpensePlatformDTO>> GetAllUserPlatforms(Guid userId)
        {
            var platforms = await _context.ExpensePlatforms.Where(x => x.UserId == userId && x.IsActive == true && x.IsActive == true).ToListAsync();
            if(!platforms.Any() || platforms == null)
            {
                return null;
            }

            var platformsDTO = _mapper.Map<List<ExpensePlatformDTO>>(platforms);
            return platformsDTO;
        }

        public async Task<bool> UpdatePlatformAsync(UpdateExpensePlatformDTO platformDTO, Guid userId, Guid platformId)
        {
            var platform = await _context.ExpensePlatforms.FirstOrDefaultAsync(x => x.Id == platformId && x.UserId == userId);
            if(platform == null)
            {
                return false;
            }

            platform.Name = platformDTO.Name;
            platform.Color = platformDTO.Color;
            platform.UpdatedAt = DateTime.Now;
            _context.ExpensePlatforms.Update(platform);
            var isUpdated = await _context.SaveChangesAsync();
            return isUpdated > 0;
        }

        public async Task<bool> DeltePlatformAsync(Guid platformId, Guid userId)
        {
            var platform = await _context.ExpensePlatforms.FirstOrDefaultAsync(x => x.Id == platformId && x.UserId == userId);
            if(platform == null)
            {
                return false;
            }

            platform.IsActive = false;
            platform.UpdatedAt = DateTime.Now;
            _context.ExpensePlatforms.Update(platform);
            var isDeleted = await _context.SaveChangesAsync();
            return isDeleted > 0;
        }
    }
}