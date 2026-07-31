using Balikesirspor.Web.Data;
using Balikesirspor.Web.Services.Abstract;
using Balikesirspor.Web.Services.Concrete;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- MVC ----------
builder.Services.AddControllersWithViews();

// ---------- VERITABANI ----------
builder.Services.AddDbContext<BalikesirsporDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- SERVIS KATMANI (Dependency Injection) ----------
// Controller "IHaberService" ister; DI konteyneri ona "HaberService" verir.
// Yarin baska bir implementasyona gecersen SADECE bu satiri degistirirsin.
// AddScoped = her HTTP istegi icin 1 nesne (DbContext ile ayni omur -> dogru secim).
builder.Services.AddScoped<ISayfaService, SayfaService>();
builder.Services.AddScoped<IHaberService, HaberService>();
builder.Services.AddScoped<IOyuncuService, OyuncuService>();
builder.Services.AddScoped<IMacService, MacService>();
builder.Services.AddScoped<IIletisimService, IletisimService>();
builder.Services.AddScoped<ITeknikEkipService, TeknikEkipService>();
builder.Services.AddScoped<IPuanDurumuService, PuanDurumuService>();
builder.Services.AddScoped<IGaleriService, GaleriService>();
builder.Services.AddScoped<ISponsorService, SponsorService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ---------- ROUTING ----------
// Area rotasi DAIMA default rotadan ONCE gelmelidir.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
