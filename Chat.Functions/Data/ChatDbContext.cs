using Chat.Functions.Models;
using Microsoft.EntityFrameworkCore;

namespace Chat.Functions.Data
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options)
        {

        }
        public DbSet<Post> Posts { get; set; }
    }
}
