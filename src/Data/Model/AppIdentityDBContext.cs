using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared.Model;
using Services = Shared.Model.Service;

namespace Data.Model
{
	public class AppIdentityDBContext : IdentityDbContext<User>
	{
        public AppIdentityDBContext(DbContextOptions<AppIdentityDBContext> options) : base(options)
		{ }

		public DbSet<Services> Services { get; set; } = default!;
		public DbSet<ServicePrice> ServicePrice { get; set; } = default!;
		public DbSet<ServiceLogs> ServiceLogs { get; set; } = default!;
		public DbSet<TimeLog> TimeLog { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }	
}
