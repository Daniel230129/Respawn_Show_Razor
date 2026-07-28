using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloAdmins", policy => policy.RequireRole("Administrador", "Admin", "Cliente")); // Nota: Quita "Cliente" de aquí, es solo para explicar. Lo correcto es abajo.
});

// CORRECCIÓN REAL DE LA POLÍTICA:
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloAdmins", policy => policy.RequireRole("Administrador", "Admin"));
});

// 2. CONFIGURAMOS LAS PÁGINAS Y LE PONEMOS LOS CANDADOS A LAS CARPETAS
builder.Services.AddRazorPages(options =>
{
    // Bloquea toda la carpeta Admin y exige la política "SoloAdmins"
    options.Conventions.AuthorizeFolder("/Admin", "SoloAdmins");

    // Bloquea la carpeta MisPedidos (cualquier usuario logueado puede entrar)
    options.Conventions.AuthorizeFolder("/MisPedidos");
});

// 3. Registramos los clientes HTTP
builder.Services.AddHttpClient<Respawn_Show_Razor.Services.ProductoService>();
builder.Services.AddHttpClient<Respawn_Show_Razor.Services.PedidoService>();
builder.Services.AddHttpClient<Respawn_Show_Razor.Pages.Auth.LoginModel>();
builder.Services.AddHttpClient<Respawn_Show_Razor.Pages.Auth.RegistroModel>();

// 4. Configuración de Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();