using BhutanStay.Db.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BhutanStay.Db.Context;

public class BhutanStayDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
{
    public BhutanStayDbContext()
    {
    }

    public BhutanStayDbContext(DbContextOptions<BhutanStayDbContext> options) : base(options) => Database.EnsureCreated();

    public DbSet<User> User { get; set; }
    public DbSet<UserRole> UserRole { get; set; }
    public DbSet<TokenData> TokenData { get; set; }
    public DbSet<SystemSetting> SystemSetting { get; set; }

    public DbSet<PropertyType> PropertyType { get; set; }
    public DbSet<RoomType> RoomType { get; set; }

    public DbSet<Owner> Owner { get; set; }
    public DbSet<Property> Property { get; set; }
    public DbSet<PropertyAmenity> PropertyAmenity { get; set; }

    public DbSet<Room> Room { get; set; }
    public DbSet<RoomAmenity> RoomAmenity { get; set; }

    public DbSet<SeasonalPricing> SeasonalPricing { get; set; }
    public DbSet<RoomSeasonalPricing> RoomSeasonalPricing { get; set; }

    public DbSet<Guest> Guest { get; set; }
    public DbSet<Booking> Booking { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            optionsBuilder.UseNpgsql("Server=localhost;Port=5432;Database=bhutan_stay_db;User Id=postgres;Password=hpms@2026;Enlist=false;");
            //optionsBuilder.UseNpgsql("Server=172.19.9.72;Port=5432;Database=bhutan_stay_db;User Id=postgres;Password=ep!sdevdb;Enlist=false;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //base.OnModelCreating(modelBuilder);
        modelBuilder.HasPostgresExtension("dblink");
        //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(User).Assembly);

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IdentityUser>().ToTable("asp_net_users");
        modelBuilder.Entity<IdentityRole>().ToTable("asp_net_roles");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("asp_net_user_claims");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("asp_net_role_claims");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("asp_net_user_logins");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("asp_net_user_roles");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("asp_net_user_tokens");
    }
}