using TugasLKM1.Helpers;
using TugasLKM1.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddSingleton<DbConnection>();

// Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<GuideRepository>();
builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<DestinationRepository>();
builder.Services.AddScoped<ReviewRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();