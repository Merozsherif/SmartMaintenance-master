using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;

namespace SM.Infra.Data;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : IdentityDbContext<User, IdentityRole<int>, int>(options)
{
      public DbSet<RefreshToken> RefreshTokens { get; set; }
      public DbSet<Customer> Customers { get; set; }
      public DbSet<MaintenanceRequest> Requests { get; set; }
      public DbSet<Attachment> Attachments { get; set; }


      protected override void OnModelCreating(ModelBuilder builder)
      {
            base.OnModelCreating(builder);
      }
}
