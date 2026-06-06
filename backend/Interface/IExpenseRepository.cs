using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models.DTO;

namespace backend.Interface
{
    public interface IExpenseRepository
    {
        public Task<bool> CreateExpenseAsync(ExpenseDTO expenseDTO, Guid userId);
        public Task<ExpenseDTO> GetExpenseByIdAsync(Guid expenseId, Guid userId);
        public Task<bool> UpdateExpenseAsync(ExpenseDTO expenseDTO, Guid expenseId,Guid userId);
        public Task<List<ExpenseDTO>> GetExpensesByUserAsync(Guid userId);
    }
}