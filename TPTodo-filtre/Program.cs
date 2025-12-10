using TPTodo_filtre.Filtres;
using TPTodo_filtre.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new LogFilter());
});

// Sessions
builder.Services.AddSession();

// Injection de dépendances
builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
builder.Services.AddScoped<ITodoService, TodoService>();   

var app = builder.Build();

// MiddleWare
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseStaticFiles();

app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
