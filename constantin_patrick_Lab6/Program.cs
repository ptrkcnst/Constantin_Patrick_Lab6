using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<constantin_patrick_Lab6Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("constantin_patrick_Lab6Context") ?? throw new InvalidOperationException("Connection string 'constantin_patrick_Lab6Context' not found.")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();
