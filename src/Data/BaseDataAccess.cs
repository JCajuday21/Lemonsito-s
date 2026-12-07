using Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shared.Model;

namespace Data
{
	public class BaseDataAccess
	{
        //public DbContextOptionsBuilder<AppIdentityDBContext> Builder = new DbContextOptionsBuilder<AppIdentityDBContext>();
        //private readonly ConfigurationOptions configuration;

        //public BaseDataAccess(IOptions<ConfigurationOptions> options)
        //{
        //	this.configuration = options.Value;
        //	this.InitializeDbContext();
        //}

        //private void InitializeDbContext()
        //{
        //	string? connectionString = this.configuration.ConnectionString;

        //	//this.Builder.UseNpgsql(connectionString);
        //	this.Builder.UseSqlServer(connectionString);
        //}
        public BaseDataAccess()
        {  }
    }
}
