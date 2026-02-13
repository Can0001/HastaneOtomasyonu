using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.Business.Concrete;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.DataAccess.Concrete;
using HastaneOtomasyonu.DataAccess.Concrete.EntityFramework;
using HastaneOtomasyonu.Entities.Concrete; 
using HastaneOtomasyonu.WebUI.Helpers;     
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IDoktorService, DoktorManager>();
builder.Services.AddScoped<IDoktorDal, EfDoktorDal>();

builder.Services.AddScoped<IPoliklinikService, PoliklinikManager>();
builder.Services.AddScoped<IPoliklinikDal, EfPoliklinikDal>();

builder.Services.AddScoped<IHastaService, HastaManager>();
builder.Services.AddScoped<IHastaDal, EfHastaDal>();

builder.Services.AddScoped<IRandevuService, RandevuManager>();
builder.Services.AddScoped<IRandevuDal, EfRandevuDal>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.Cookie.Name = "HastaneCookie"; 
        options.AccessDeniedPath = "/Login/Index";
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    
    HastaneContext context = new HastaneContext();

    var yonetici = context.Kullanicilar.FirstOrDefault(x => x.KullaniciAdi == "kral");

    if (yonetici == null)
    {
        context.Kullanicilar.Add(new Kullanici
        {
            KullaniciAdi = "kral",
            Sifre = HashHelper.CreateSHA256("1234"),
            Rol = "Admin"
        });
        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();