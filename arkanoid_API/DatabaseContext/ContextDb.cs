using arkanoid_API.Models;
using Microsoft.EntityFrameworkCore;

namespace arkanoid_API.DatabaseContext;

public class ContextDb: DbContext
{
    public ContextDb(DbContextOptions<ContextDb> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<BallSkin>  BallSkins { get; set; }
    public DbSet<User_BallSkin>  User_BallSkins { get; set; }
}