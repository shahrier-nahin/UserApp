using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserApp.Web.Models;

namespace UserApp.Web.Data;

public class AppDbContext : IdentityDbContext<Users>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // IMPORTANT: UNIQUE INDEX (storage-level)
        builder.Entity<Users>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
