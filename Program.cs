using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using _2380600634_HoDacHiep_BTVNBUOI6.Models;
using _2380600634_HoDacHiep_BTVNBUOI6.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. CẤU HÌNH DATABASE (EF CORE)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CẤU HÌNH IDENTITY (Quản lý Đăng nhập, Đăng ký, Phân quyền)
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// 3. ĐĂNG KÝ REPOSITORY (Để Controller có thể lấy dữ liệu Sản phẩm, Danh mục)
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

// 4. THÊM RAZOR PAGES (Bắt buộc phải có để chạy được giao diện trang Đăng nhập)
builder.Services.AddRazorPages();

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

// 5. KÍCH HOẠT XÁC THỰC (Lưu ý: UseAuthentication PHẢI nằm TRƯỚC UseAuthorization)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 6. MAP ĐƯỜNG DẪN CHO RAZOR PAGES (Giao diện Identity)
app.MapRazorPages();

app.Run();