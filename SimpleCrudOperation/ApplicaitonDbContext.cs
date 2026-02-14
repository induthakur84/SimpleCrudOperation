
using Microsoft.EntityFrameworkCore;
using SimpleCrudOperation.Models;

namespace SimpleCrudOperation
{
    public class ApplicaitonDbContext: DbContext
    {
        // it user for track all the changes
        public ApplicaitonDbContext(DbContextOptions<ApplicaitonDbContext> options) : base(options) { }


        public DbSet<Product> Products { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
}
