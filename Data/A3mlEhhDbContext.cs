using Microsoft.EntityFrameworkCore;
using A3melEhh.Models;
namespace A3melEhh.Data
{
    public class A3mlEhhDbContext : DbContext
    {
        public A3mlEhhDbContext(DbContextOptions<A3mlEhhDbContext> options) : base(options){}

        public DbSet<Events> Events { get; set; }
        public DbSet<task_to_be_done> task_to_be_done { get; set; }
    }
}