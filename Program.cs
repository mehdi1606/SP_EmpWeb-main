using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SP_Emp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Disabled for easier development access
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// Initialize default admin user before starting the app
await InitializeDefaultUserAsync(app);

app.Run();

// Local function to initialize default admin user
async Task InitializeDefaultUserAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var defaultUser = await userManager.FindByNameAsync("admin");
        
        if (defaultUser == null)
        {
            defaultUser = new IdentityUser
            {
                UserName = "admin",
                Email = "admin@example.com",
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(defaultUser, "Admin@123");
            if (result.Succeeded)
            {
                Console.WriteLine("===========================================");
                Console.WriteLine("DEFAULT ADMIN USER CREATED!");
                Console.WriteLine("Username: admin");
                Console.WriteLine("Password: Admin@123");
                Console.WriteLine("===========================================");
            }
            else
            {
                Console.WriteLine("Failed to create default user:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"  - {error.Description}");
                }
            }
        }
        else
        {
            Console.WriteLine("Default admin user already exists.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Could not create default user: {ex.Message}");
    }
}
