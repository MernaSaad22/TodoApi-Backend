using Microsoft.EntityFrameworkCore;
using TodoApi.Moldels;

namespace TodoApi.Models
{
    
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options) : base(options)
        {
        }


        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<User> Users { get; set; }
    }
}