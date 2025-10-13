using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.LogicaNegocio.Usuario;
using ControlClientes.DA.Repositorios;
using ControlClientes.LN.Mapeos;
using ControlClientes.LN.Usuarios;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IClienteLN, ClienteLN>();
builder.Services.AddScoped<IClienteDA, ClienteRepositorio>();

builder.Services.AddSingleton<IClienteDA, ClienteRepositorio>();
builder.Services.AddSingleton<IClienteLN, ClienteLN>();

builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Clientes}/{action=ListadoClientes}/{id?}");

app.Run();
