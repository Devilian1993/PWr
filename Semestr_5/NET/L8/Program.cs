var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "quadraticEquation",
    pattern: "Tool/Solve/{a}/{b}/{c}",
    defaults: new { controller = "Tool", action = "Solve" });

app.MapControllerRoute(
    name: "gameSet",
    pattern: "Set,{n}",
    defaults: new { controller = "Game", action = "Set" });

app.MapControllerRoute(
    name: "gameDraw",
    pattern: "Draw",
    defaults: new { controller = "Game", action = "Draw" });

app.MapControllerRoute(
    name: "gameGuess",
    pattern: "Guess,{guess}",
    defaults: new { controller = "Game", action = "Guess" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tool}/{action=Solve}/{a=2}/{b=3}/{c=4}");


app.Run();