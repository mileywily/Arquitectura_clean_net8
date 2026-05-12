using Microsoft.EntityFrameworkCore;
using TodoList01.Models;

namespace TodoList01.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TodoItem> TodoItems { get; set; }
    }

}
