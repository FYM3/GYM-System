using GYMSystem.Enities.Identity;
using GYMSystem.Entites;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GYMSystem.Context
{
    public class GymDBContext : IdentityDbContext<ApplicationUser>
    {
        public GymDBContext(DbContextOptions<GymDBContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSets

          public DbSet<Member> Members { get; set; } = default!;
          public DbSet<Plan> Plans { get; set; } = default!;
          public DbSet<Session> Sessions { get; set; } = default!;
          public DbSet<Trainer> Trainers { get; set; } = default!;
          public DbSet<MemberShip> MemberShips { get; internal set; }

        #endregion
    }
}
