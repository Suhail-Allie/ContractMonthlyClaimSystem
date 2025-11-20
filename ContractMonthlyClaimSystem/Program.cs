using ContractMonthlyClaimSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<FileUploadService>();
builder.Services.AddSingleton<ClaimService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map additional routes for new controllers
app.MapControllerRoute(
    name: "coordinator",
    pattern: "Coordinator/{action=Dashboard}",
    defaults: new { controller = "Coordinator" });

app.MapControllerRoute(
    name: "manager",
    pattern: "Manager/{action=Dashboard}",
    defaults: new { controller = "Manager" });

app.MapControllerRoute(
    name: "hr",
    pattern: "HR/{action=Dashboard}",
    defaults: new { controller = "HR" });

app.Run();