using WheelApp.Services;

var builder = WebApplication.CreateBuilder(args);

// إضافة خدمة Razor Pages
builder.Services.AddRazorPages();

// تسجيل خدمة التعامل مع ملف الأسماء (Singleton عشان يتشارك الملف بين الطلبات)
builder.Services.AddSingleton<NamesFileService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Endpoint بسيط يرجع اسم عشوائي (يُستخدم من صفحة العجلة عبر JavaScript)
app.MapGet("/api/spin", (NamesFileService namesService) =>
{
    var names = namesService.GetNames();
    if (names.Count == 0)
    {
        return Results.Json(new { success = false, message = "لا توجد أسماء مضافة بعد" });
    }

    var random = new Random();
    int index = random.Next(names.Count);

    return Results.Json(new { success = true, index, name = names[index] });
});

app.Run();
