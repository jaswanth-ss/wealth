using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Data;
using backend.Interface;
using backend.Models.Domain;
using backend.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace backend.Service
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public ExpenseRepository(IMapper mapper, AppDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }
        public async Task<bool> CreateExpenseAsync(ExpenseDTO expenseDTO, Guid userId)
        {
            var expense = _mapper.Map<ExpenseModel>(expenseDTO);
            expense.Id = Guid.NewGuid();

            var expenseSummary = await _context.ExpenseSummaries.FirstOrDefaultAsync(e => e.UserId == userId);
            if(expenseSummary != null)
            {
                expenseSummary.TotalAmount += expense.Amount;
                _context.ExpenseSummaries.Update(expenseSummary);
                await _context.SaveChangesAsync();
            }

            if(expense.CreatedAt == DateTime.MinValue)
            {
                expense.CreatedAt = DateTime.UtcNow;
            }
            
            if(expense.UpdatedAt == DateTime.MinValue)
            {
                expense.UpdatedAt = DateTime.UtcNow;
            }

            expense.UserId = userId;
            _context.Expenses.Add(expense);
            var isCreated = await _context.SaveChangesAsync();
            return isCreated > 0;
        }

        public async Task<ExpenseDTO> GetExpenseByIdAsync(Guid expenseId, Guid userId)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);
            if(expense == null)
            {
                return null;
            }

            var expenseDTO = _mapper.Map<ExpenseDTO>(expense);
            return expenseDTO;
            
        }

        public async Task<bool> UpdateExpenseAsync(ExpenseDTO expenseDTO, Guid expenseId, Guid userId)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);
            if(expense == null)
            {
                return false;
            }

            if(expenseDTO.Amount != expense.Amount)
            {
                var expenseSummary = await _context.ExpenseSummaries.FirstOrDefaultAsync(e => e.UserId == userId);
                if(expenseSummary != null)
                {
                    expenseSummary.TotalAmount = expenseSummary.TotalAmount - expense.Amount + expenseDTO.Amount;
                    _context.ExpenseSummaries.Update(expenseSummary);
                    await _context.SaveChangesAsync();
                }
            }

            expense.Amount = expenseDTO.Amount;
            expense.Source = expenseDTO.Source;
            expense.Items = expenseDTO.Items;
            expense.Purpose = expenseDTO.Purpose;
            expense.PaymentMethod = expenseDTO.PaymentMethod;
            expense.PaymentDetails = expenseDTO.PaymentDetails;
            expense.Notes = expenseDTO.Notes;
            expense.UpdatedAt = DateTime.UtcNow;
            _context.Expenses.Update(expense);
            var isUpdated = await _context.SaveChangesAsync();
            return isUpdated > 0;

        }

        public async Task<List<ExpenseDTO>> GetExpensesByUserAsync(Guid userId)
        {
            var expenses = _context.Expenses.Where(x => x.UserId == userId).OrderBy(x => x.CreatedAt);
            if(expenses == null)
            {
                return null;
            }

            var expensesDTO = _mapper.Map<List<ExpenseDTO>>(expenses);
            return expensesDTO;
        }
    }
}