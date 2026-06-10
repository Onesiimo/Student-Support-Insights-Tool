using StudentSupportInsights.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Application services
builder.Services.AddSingleton<DataStore>();      // holds the loaded dataset
builder.Services.AddScoped<DataService>();       // parse + validate
builder.Services.AddScoped<AnalysisService>();   // analyse + recommend

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
