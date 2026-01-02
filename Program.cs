using LeaveManagementSystem.Data;
using LeaveManagementSystem.Data.Repositories;
using LeaveManagementSystem.Mappings;
using LeaveManagementSystem.Middleware;
using LeaveManagementSystem.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Serilog
builder.Host.UseSerilog((ctx, log) =>
{
    log.ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console();
});
#endregion

#region Controllers
builder.Services.AddControllers();
#endregion

#region FluentValidation (NET 9 SAFE)
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
#endregion

#region OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
#endregion

#region EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Repositories
builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
builder.Services.AddScoped<IApprovalRepository, ApprovalRepository>();
#endregion

#region Services
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();
#endregion

#region AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
#endregion

var app = builder.Build();

app.Lifetime.ApplicationStarted.Register(() =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    var addresses = app.Urls;

    foreach (var address in addresses)
    {
        logger.LogInformation("Application running at: {Address}", address);

        if (app.Environment.IsDevelopment())
        {
            logger.LogInformation("Swagger/OpenAPI: {Address}/openapi", address);
            logger.LogInformation("Scalar UI: {Address}/scalar", address);
        }
    }
});


#region Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseSerilogRequestLogging();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
#endregion

app.Run();