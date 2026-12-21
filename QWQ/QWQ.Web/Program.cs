using QWQ.Web.BLL;
using QWQ.Web.DAL;
using QWQ.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });
builder.Services.AddScoped<IAccountBLL, AccountBLL>();
builder.Services.AddScoped<IAccountDAL, AccountDAL>();

builder.Services.AddScoped<IWalletBLL, WalletBLL>();
builder.Services.AddScoped<IWalletDAL, WalletDAL>();

builder.Services.AddScoped<ITransactionBLL, TransactionBLL>();
builder.Services.AddScoped<ITransactionDAL, TransactionDAL>();

builder.Services.AddScoped<IStatisticsBLL, StatisticsBLL>();
builder.Services.AddScoped<IStatisticsDAL, StatisticsDAL>();

builder.Services.AddScoped<IAIChatDAL, AIChatDAL>();

builder.Services.AddHttpClient<IGroqAIService, GroqAIService>(client =>
{
    client.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
    client.Timeout = TimeSpan.FromSeconds(45);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
