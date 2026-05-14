using System.Text;
using Mealfolio.API;
using Mealfolio.API.BusinessLogic;
using Mealfolio.DataAccess.DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped<IUserDAO, UserDB>();
builder.Services.AddScoped<IShoppingListDAO, ShoppingListDB>();
builder.Services.AddScoped<IOrderlineDAO, OrderlineDB>();
builder.Services.AddScoped<IProductDAO, ProductDB>();
builder.Services.AddScoped<IShoppingListBL, ShoppingListBL>();
builder.Services.AddScoped<IOrderlineBL, OrderlineBL>();
builder.Services.AddScoped<IUserBL, UserBL>();
builder.Services.AddScoped<IProductBL, ProductBL>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// api authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(builder.Configuration["JWTSettings:Secret"])),
			ValidateIssuer = false,
			ValidateAudience = false
		};
	});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

namespace Mealfolio.API
{
    public partial class Program { }
}
