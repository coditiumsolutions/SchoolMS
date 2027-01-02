using SchoolMS.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddSingleton<SchoolSetupStore>();
builder.Services.AddScoped<CrudRepository>();

var app = builder.Build();
app.Services.GetRequiredService<SchoolSetupStore>().EnsureReady();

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
    name: "admin-records",
    pattern: "Admin/{table}/{action=Index}/{id?}",
    defaults: new { area = "Admin", controller = "Records" },
    constraints: new { table = new SchemaTableRouteConstraint() });

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
