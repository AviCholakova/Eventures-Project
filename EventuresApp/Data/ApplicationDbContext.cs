
using EventuresApp.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventuresApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<EventuresUser,EventuresRole,string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options)
            :base(options) 
        { 
           
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            

            builder.Entity<Event>()
                .HasOne(e => e.Owner)
                .WithMany()
                .HasForeignKey(e => e.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Event>()
                .Property(e => e.PricePerTicket)
                .HasPrecision(18, 2);
            //AddRole for Users project
            builder.Entity<EventuresRole>(options=>options.HasData(new EventuresRole { Id="AdminId",Name="Admin",NormalizedName="ADMIN"}));
            builder.Entity<EventuresRole>(options=>options.HasData(new EventuresRole { Id="ClientId",Name="Client",NormalizedName="CLIENT"}));

            base.OnModelCreating(builder);
        }
        public DbSet<Event> Events { get; set; } = null!;
        
    }

}
