using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Biblioteca_Wiki.Models;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la protección de datos para que las claves no se pierdan
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"./keys"))  // Configura el directorio para las claves
    .SetApplicationName("Biblioteca_Wiki");  // Nombre de la aplicación para identificar las claves

// 2. Agregar DbContext para acceder a la base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Agregar sesión y la caché distribuida para la gestión de sesiones
builder.Services.AddDistributedMemoryCache();  // Para la caché en memoria
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Configura el tiempo de inactividad de la sesión
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;  // Asegura que las cookies sean esenciales
});

// 4. Agregar HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// 5. Agregar autenticación y configuración de cookies
builder.Services.AddAuthentication("MiCookie")
    .AddCookie("MiCookie", options =>
    {
        options.LoginPath = "/Cuenta/Login";  // Si no está autenticado, redirige a Login
    });

// 6. Agregar autorización
builder.Services.AddAuthorization();  // Este es el servicio de autorización

// 7. Configuración de SMTP desde `appsettings.json` (necesario para recuperación de contraseña)
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// 8. Agregar controladores
builder.Services.AddControllersWithViews();  // Agregar servicio para controladores

// 9. Construcción de la app
var app = builder.Build();

// 10. Configuración de Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();  // Usar las sesiones configuradas
app.UseAuthentication();  // Autenticación
app.UseAuthorization();  // Autorización

// 11. Definir las rutas de la aplicación
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 12. Ejecutar la app
app.Run();
