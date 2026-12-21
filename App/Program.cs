using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Listas guardadas: no banco do ERP ou, em desenvolvimento com DADOS_DE_EXEMPLO=1, só na memória.
if (builder.Environment.IsDevelopment() && builder.Configuration["DADOS_DE_EXEMPLO"] == "1")
    builder.Services.AddSingleton<App.Models.IRepositorioListas, App.Models.RepositorioListasExemplo>();
else
    builder.Services.AddSingleton<App.Models.IRepositorioListas, App.Models.RepositorioListasErp>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
