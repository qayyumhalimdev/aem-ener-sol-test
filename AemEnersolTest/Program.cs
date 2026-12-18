using AemEnersolTest.Interfaces;
using AemEnersolTest.Models.Contexts;
using AemEnersolTest.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHttpClient("AemApiClient", client =>
{
    string aemApiBaseUrl = builder.Configuration["AemApi:BaseUrl"] ?? string.Empty;
    int aemApiTimeout = builder.Configuration.GetValue<int?>("AemApi:TimeoutSeconds") ?? 30;

    client.BaseAddress = new Uri(aemApiBaseUrl.EndsWith('/') ? aemApiBaseUrl : aemApiBaseUrl + "/");
    client.Timeout = TimeSpan.FromSeconds(aemApiTimeout);
});

builder.Services.AddTransient<IAemApiClient, AemApiClient>();
builder.Services.AddTransient<IPlatformWellParser, PlatformWellParser>();
builder.Services.AddScoped<IPlatformWellService, PlatformWellService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    AppDbContext appDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    appDbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
