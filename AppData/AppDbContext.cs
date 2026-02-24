using backend_task.AppModels;
using Microsoft.EntityFrameworkCore;

namespace backend_task.AppData
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

                public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
                 public DbSet<Ticket> Tickets { get; set; }
            public DbSet<TicketComment> TicketComments { get; set; }
         public DbSet<TicketStatusLog> TicketStatusLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "MANAGER" },
                         new Role { Id = 2, Name = "SUPPORT" },
                new Role { Id = 3, Name = "USER" }
            );

            modelBuilder.Entity<User>(entity =>
            {
                        entity.HasIndex(e => e.Email).IsUnique();
                entity.HasOne(d => d.Role).WithMany().HasForeignKey(p => p.RoleId);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                                entity.HasOne(d => d.Creator)
                      .WithMany()
                                .HasForeignKey(p => p.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);

                                 entity.HasOne(d => d.Assignee)
                      .WithMany()
                             .HasForeignKey(p => p.AssignedTo)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TicketComment>(entity =>
            {


                             entity.HasOne(d => d.Ticket)
                      .WithMany()
                             .HasForeignKey(p => p.TicketId)
                      .OnDelete(DeleteBehavior.Cascade);



                entity.HasOne(d => d.User)
                      .WithMany()
                            .HasForeignKey(p => p.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TicketStatusLog>(entity =>
            {
                entity.HasOne(d => d.Ticket)
                      .WithMany()
                            .HasForeignKey(p => p.TicketId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.User)
                      .WithMany()
                            .HasForeignKey(p => p.ChangedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
