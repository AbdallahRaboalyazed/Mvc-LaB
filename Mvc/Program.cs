var builder = WebApplication.CreateBuilder(args);

// i send builder.Configuration so that the dependencies can read the connection string from appsettings.json
// like what we did in the console app, but there we don't have to do anything to read the connection string, because the configuration is already set up for us by default in a web application so we need to pass it, so we can just read it directly from the configuration in the dependencies project
builder.Services.AddDependencies(builder.Configuration);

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
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
