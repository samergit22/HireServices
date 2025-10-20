using Graduate.Infrastructure.ApplyMigration;
using Graduate.Infrastructure.Data;
using Graduate.Infrastructure.Migrations;
using HirePlatform.Api;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

//Calling Dependency class
builder.Services.AddDependecies(builder.Configuration);

// Optional, for advanced JSON handling
builder.Services.AddControllers()
    .AddNewtonsoftJson();



var app = builder.Build();
await app.UpdateDatabase();
app.UseSwagger();
app.UseSwaggerUI();
/////////////////////////////////////////////////////////////////////////////////////////////////////




///// Ensure the database is created and migrations are applied at startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<HireDataContext>();
        context.Database.Migrate(); 
    }
    catch (Exception ex)
    {
        // Log any errors during migration
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}


////////////////////////////////////////////////////////////////////////////////////////////////////////

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

}
else
{
    app.UseExceptionHandler("/Home/Error"); 
    app.UseHsts(); 
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

//Fetch Any Errors
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception occurred.");
        throw;
    }
});

app.Run();
