using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Domain.UserModel> Users { get; set; }
        public DbSet<Models.Domain.ExpenseModel> Expenses { get; set; }
        public DbSet<Models.Domain.ExpenseCategoryModel> ExpenseCategories { get; set; }
        public DbSet<Models.Domain.ExpensePlatformModel> ExpensePlatforms { get; set; }
        public DbSet<Models.Domain.ExpensePaymentModel> ExpensePayments { get; set; }
        public DbSet<Models.Domain.ExpenseSummaryModel> ExpenseSummaries { get; set; }
        
    }
}