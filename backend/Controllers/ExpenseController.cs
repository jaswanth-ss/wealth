using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Interface;
using backend.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseRepository _repo;
        public ExpenseController(IExpenseRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("createExpense/{userId}")]
        public async Task<IActionResult> CreateExpense(Guid userId, [FromBody] ExpenseDTO expenseDTO)
        {
            if(userId == Guid.Empty || Guid.TryParse(userId.ToString(), out _) == false)
            {
                return BadRequest("UserId is required for creating expense");
            }
            if(string.IsNullOrEmpty(expenseDTO.Amount.ToString()) || expenseDTO.Amount <= 0)
            {
                return BadRequest("Amount is required and should be greater than 0");
            }
            
            var isCreated = await _repo.CreateExpenseAsync(expenseDTO, userId);

            if (!isCreated)
            {
                return BadRequest("Failed to create expense");
            }

            return Ok("Expense created successfully");
        }
        
        [HttpGet("getExpenseById/{expenseId}/{userId}")]
        public async Task<IActionResult> GetExpenseById(Guid expenseId, Guid userId)
        {
            if(expenseId == Guid.Empty || Guid.TryParse(expenseId.ToString(), out _) == false || userId == Guid.Empty || Guid.TryParse(userId.ToString(), out _) == false)
            {
                return BadRequest("ExpenseId and UserId are required");
            }

            var expenseDTO = await _repo.GetExpenseByIdAsync(expenseId, userId);
            return Ok(expenseDTO);
        }

        [HttpPut("updateExpense/{expenseId}/{userId}")]
        public async Task<IActionResult> UpdateExpense([FromBody] ExpenseDTO expenseDTO, Guid expenseId, Guid userId)
        {
            if(expenseId == Guid.Empty || Guid.TryParse(expenseId.ToString(), out _) == false || userId == Guid.Empty || Guid.TryParse(userId.ToString(), out _) == false)
            {
                return BadRequest("ExpenseId and UserId are required");
            }

            var isUpdated = await _repo.UpdateExpenseAsync(expenseDTO, expenseId, userId);

            if (!isUpdated)
            {
                return BadRequest("Failed to update expense");
            }

            return Ok("Expense updated successfully");
        }

        [HttpGet("getExpensesByUser/{userId}")]
        public async Task<IActionResult> GetExpensesByUser(Guid userId)
        {
            if(userId == Guid.Empty || Guid.TryParse(userId.ToString(), out _) == false)
            {
                return BadRequest("UserId is not valid");
            }

            var expenses = await _repo.GetExpensesByUserAsync(userId);
            if(expenses == null || !expenses.Any())
            {
                return NotFound("Expenses are not found for the user.");
            }

            return Ok(expenses);
        }
    }
}