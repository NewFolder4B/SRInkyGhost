
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SRInkyGhost.BLL.Services;
using SRInkyGhost.Core.Interfaces.Repositories;
using SRInkyGhost.Core.Interfaces.Services;
using SRInkyGhost.DAL.DbContexts;
using SRInkyGhost.DAL.Repository;
using SRInkyGhost.DAL.UnitOfWork;
using StackExchange.Redis;
using System.Text;

namespace SRInkyGhost.API
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();
			builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
			builder.Services.AddScoped<IUserService, UserService>();
			builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
			builder.Services.AddSingleton<IConnectionMultiplexer>(
				ConnectionMultiplexer.Connect("localhost:6379"));

			builder.Services.AddDbContext<SRInkyGhostDbContext>(options =>
				options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
			builder.Services.AddCors(options =>
			{
				options.AddPolicy("AllowFrontend", policy =>
					policy.WithOrigins("http://localhost:5173", "http://192.168.1.9:5173")
						  .AllowAnyHeader()
						  .AllowAnyMethod().AllowCredentials());
			});
			builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = builder.Configuration["JWT_ISSUER"],
					ValidAudience = builder.Configuration["JWT_AUDIENCE"],
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT_KEY"]))
				};
			});
			var app = builder.Build();
			app.UseCors("AllowFrontend");
			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();

			}

			app.UseHttpsRedirection();

			app.UseAuthentication();

			app.UseAuthorization();

			app.MapControllers();

			app.Run();
		}
	}
}
