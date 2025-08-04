using Infrastructure;


var builder = WebApplication.CreateBuilder(args);








builder.Services.AddTransient<LibrosDbContext>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connStr = configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connStr))
        throw new InvalidOperationException(
            "Connection string 'DefaultConnection' is not configured.");
    return new LibrosDbContext(connStr);
});


builder.Services.AddTransient<UsuariosDbContext>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connStr = configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connStr))
        throw new InvalidOperationException(
            "Connection string 'DefaultConnection' is not configured.");
    return new UsuariosDbContext(connStr);
});


builder.Services.AddTransient<PrestamosDbContext>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connStr = configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connStr))
        throw new InvalidOperationException(
            "Connection string 'DefaultConnection' is not configured.");
    return new PrestamosDbContext(connStr);
});




builder.Services.AddControllersWithViews();


var app = builder.Build();






if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();


app.MapStaticAssets();


app.UseRouting();


app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
