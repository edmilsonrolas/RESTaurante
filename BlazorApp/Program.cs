using BlazorApp.Components;
using BlazorApp.Services;
using BlazorApp.Services.Pedidos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<IPratoService, PratoApiService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5188/");
});
builder.Services.AddHttpClient<IPedidoService, PedidoApiService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5188/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
