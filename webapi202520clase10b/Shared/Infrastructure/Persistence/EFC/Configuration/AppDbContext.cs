//using webapi202520clase10b.News.Domain.Model.Aggregates;
using webapi202520clase10b.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
//using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using webapi202520clase10b.Works.Domain.Model.Entities;

namespace webapi202520clase10b.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Application database context
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Blog>Blogs { get; set; }
    public DbSet<Post>Posts { get; set; }
    
    public DbSet<Car> Cars { get; set; }
    public DbSet<CarFiat> CarFiats { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Add the created and updated interceptor
        //builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        //builder.Entity<FavoriteSource>().HasKey(f => f.Id);
        //builder.Entity<FavoriteSource>().Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
        //builder.Entity<FavoriteSource>().Property(f => f.SourceId).IsRequired();
        //builder.Entity<FavoriteSource>().Property(f => f.NewsApiKey).IsRequired();

        builder.UseSnakeCaseNamingConvention();
    }
}