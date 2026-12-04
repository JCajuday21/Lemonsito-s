using Data.Model;
using Lemonsitos.Extensions;
using Lemonsitos.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Service;
using Shared.Enum;
using Shared.Model;
using DotNetEnv;

// Load the .env file in the current directory (default behavior)
Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ConfigurationOptions>(builder.Configuration);

//Add services to the container.
builder.Services.AddDbContext<AppIdentityDBContext>(options => options.UseNpgsql(builder.Configuration["LEMONSITOS_DB_STRING"]));

builder.Services.AddIdentity<User, IdentityRole>()
	.AddEntityFrameworkStores<AppIdentityDBContext>()
	.AddDefaultTokenProviders();

builder.Services.AddDistributedMemoryCache();

builder.Services.ConfigureAuth(builder);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddSignalR();
builder.Services.AddResponseCompression(opts =>
{
	opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
	   new[] { "application/octet-stream" });
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.ConfigureSwagger();

builder.Services.AddScoped<IRegisterDataAccess, RegisterDataAccess>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
	{
		var dbContext = scope.ServiceProvider.GetRequiredService<AppIdentityDBContext>();
		dbContext.Database.Migrate();

		var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
		if (!await roleManager.RoleExistsAsync(UserRoles.Admin))
		{
			IdentityRole admin = new IdentityRole(UserRoles.Admin);

			var result = await roleManager.CreateAsync(admin);
			await roleManager.AddClaimAsync(admin, new System.Security.Claims.Claim("Role", UserRoles.Admin));
		}
		if (!await roleManager.RoleExistsAsync(UserRoles.User))
		{
			IdentityRole user = new IdentityRole(UserRoles.User);

			await roleManager.CreateAsync(user);
			await roleManager.AddClaimAsync(user, new System.Security.Claims.Claim("Role", UserRoles.User));
		}
	}

	if (builder.Configuration.GetValue<bool>("IsShowSwaggerUI"))
	{
		app.UseSwagger();
		app.UseSwaggerUI();
	}
	
	app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();
app.UseForwardedHeaders();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<HttpResponseMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
