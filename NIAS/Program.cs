using Microsoft.EntityFrameworkCore;
using NIAS.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ إضافة دعم الـ Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // مدة الجلسة 60 دقيقة
    options.Cookie.HttpOnly = true;                 // لا يمكن الوصول للكوكيز عبر JavaScript
    options.Cookie.IsEssential = true;              // ضرورية لعمل النظام حتى مع رفض ملفات تعريف الارتباط الاختيارية
});

// إعداد قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//// ✅ لتخزين البيانات الأساسية للموقع (اختياري للتعبئة الأولية)
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//    SeedData.Initialize(context);
//}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ تفعيل الـ Session (يجب أن يكون قبل Authorization)
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "controlPanle",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


