
using Microsoft.EntityFrameworkCore;
using SRInkyGhost.Core.Interfaces.Repositories;
using SRInkyGhost.DAL.DbContexts;
using SRInkyGhost.DAL.Repository;
using SRInkyGhost.DAL.UnitOfWork;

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
			builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));

			builder.Services.AddDbContext<SRInkyGhostDbContext>(options =>
				options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
