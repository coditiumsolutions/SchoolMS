using SchoolMS.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddScoped<SchoolRepository>();
builder.Services.AddScoped<BranchRepository>();
builder.Services.AddScoped<AcademicSessionRepository>();
builder.Services.AddScoped<ClassRepository>();
builder.Services.AddScoped<SectionRepository>();
builder.Services.AddScoped<SubjectRepository>();

var app = builder.Build();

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
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
