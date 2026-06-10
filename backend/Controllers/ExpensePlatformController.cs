using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Interface;
using backend.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensePlatformController : ControllerBase
    {
        private readonly IExpensePlatformRepository _repo;
        public ExpensePlatformController(IExpensePlatformRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("createPlatform/{userId}")]
        public async Task<IActionResult> CreatePlatform([FromBody]UpdateExpensePlatformDTO platformDTO, Guid userId)
        {
            if(userId == Guid.Empty)
            {
                return BadRequest("UserId cannot be empty");
            }

            var isCreated = await _repo.CreatePlatformAsync(platformDTO, userId);
            if (!isCreated)
            {
                return BadRequest("Failed to create platform");
            }

            return Ok("Platform Created Successfully");
        }

        [HttpGet("getAllPlatforms")]
        public async Task<IActionResult> GetAllPlatforms()
        {
            var platforms = await _repo.GetAllExpensePlatforms();
            if(!platforms.Any() || platforms == null)
            {
                return NotFound("Platforms Not Found");
            }

            return Ok(platforms);
        }

        [HttpGet("getPlatformsByUser/{userId}")]
        public async Task<IActionResult> GetPlaformsByUser(Guid userId)
        {
            if(userId == Guid.Empty)
            {
                return BadRequest("UserId cannot be null");
            }

            var platforms = await _repo.GetAllUserPlatforms(userId);
            if(platforms == null || !platforms.Any())
            {
                return NotFound("No Platforms found");
            }

            return Ok(platforms);
        }

        [HttpPut("updatePlatform/{userId}/{platformId}")]
        public async Task<IActionResult> UpdatePlatform([FromBody] UpdateExpensePlatformDTO platformDTO, Guid platformId, Guid userId)
        {
            if(platformId == Guid.Empty || userId == Guid.Empty)
            {
                return BadRequest("UserId or PlatformId is null");
            }

            var isUpdated = await _repo.UpdatePlatformAsync(platformDTO, userId, platformId);
            if (!isUpdated)
            {
                return BadRequest("Platform cannot be updated");
            }

            return Ok("Platform updated successfully");
        }

        [HttpDelete("deletePlatform/{userId}/{platformId}")]
        public async Task<IActionResult> DeletePlatform(Guid userId, Guid platformId)
        {
            if(userId == Guid.Empty || platformId == Guid.Empty)
             {
                return BadRequest("UserId or PlatformId is null");
            }

            var isDeleted = await _repo.DeltePlatformAsync(userId, platformId);
            if (!isDeleted)
            {
                return BadRequest("Platform cannot be deleted");
            }

            return Ok("Platform deleted successfully");
        }
    }
}