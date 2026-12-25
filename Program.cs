using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=DemoMVC.db"));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var roleName in new[]
    {
        "Administrator", "Manager", "ExamStaff", "Examiner",
        "AppealStaff", "CertificateStaff", "Viewer"
    })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    if (!await db.ExamSkills.AnyAsync())
    {
        db.ExamSkills.AddRange(
            new ExamSkill { Code = "LISTENING", Name = "Nghe", SortOrder = 1, IsActive = true },
            new ExamSkill { Code = "SPEAKING", Name = "Nói", SortOrder = 2, IsActive = true },
            new ExamSkill { Code = "READING", Name = "Đọc", SortOrder = 3, IsActive = true },
            new ExamSkill { Code = "WRITING", Name = "Viết", SortOrder = 4, IsActive = true });
    }

    if (!await db.ExamScoreConfigurations.AnyAsync())
    {
        db.ExamScoreConfigurations.Add(new ExamScoreConfiguration
        {
            Name = "Cau hinh CDR mac dinh cho duyet",
            EffectiveFrom = DateTime.UtcNow.Date,
            RequiredSkillCount = 4,
            MinimumSkillScore = 18,
            MinimumTotalScore = 72,
            MaximumSkillScore = 25,
            MaximumTotalScore = 100,
            RoundingRule = "Khong lam tron",
            IsActive = false
        });
    }

    if (!await db.AchievementLevels.AnyAsync())
    {
        db.AchievementLevels.AddRange(
            new AchievementLevel { Code = "LEVEL_1", Name = "Dat 1", IsPassed = false, IsActive = true },
            new AchievementLevel { Code = "LEVEL_2", Name = "Dat 2", IsPassed = false, IsActive = true },
            new AchievementLevel { Code = "LEVEL_3", Name = "Dat 3", IsPassed = true, IsActive = true },
            new AchievementLevel { Code = "LEVEL_4", Name = "Dat 4", IsPassed = true, IsActive = true });
    }

    await db.SaveChangesAsync();

    if (app.Environment.IsDevelopment()
        && builder.Configuration.GetValue<bool>("SeedData:Enabled"))
    {
        await DemoDataSeeder.SeedAsync(db);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "login",
    pattern: "Account/Login",
    defaults: new { controller = "Home", action = "Login" });

app.MapControllerRoute(
    name: "account",
    pattern: "Account/{action=Login}/{id?}",
    defaults: new { controller = "Account" });

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
