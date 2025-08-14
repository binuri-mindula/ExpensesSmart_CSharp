using Microsoft.EntityFrameworkCore;

namespace expensesSmart.Models
{
    public class ExpensesDbContext : DbContext
    {
        public DbSet<Expense> Expenses { get; set; }

        public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options):base(options)
        {
            
        }
    }
}
