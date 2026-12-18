using ClubesDeportivos.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);
builder.Configuration.AddEnvironmentVariables();

var conexion = builder.Configuration.GetConnectionString("ClubesDeportivos")
    ?? throw new InvalidOperationException("Configura la conexión ClubesDeportivos según el README.");

builder.Services.AddDbContext<ClubesContext>(options =>
    options.UseMySql(conexion, new MariaDbServerVersion(new Version(10, 4, 32))));

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (_, campo) => $"El valor de «{campo}» no es válido.");
    options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(
        campo => $"El valor de «{campo}» no es válido.");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("es-EC")
    .AddSupportedCultures("es-EC")
    .AddSupportedUICultures("es-EC"));
app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Clubes}/{action=Index}/{id:int?}");

app.Run();
