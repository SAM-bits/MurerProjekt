using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(config);

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPersonRepo, PersonRepo>();
builder.Services.AddScoped<MaterialsRepo>();
builder.Services.AddScoped<ProjectHouse>();
//builder.Services.AddScoped<AmountRegister>();
builder.Services.AddScoped<AmountService>();
builder.Services.AddScoped<ProjektHouseRepo>();
builder.Services.AddScoped<AdditionsInput>();
builder.Services.AddScoped<Addition>();
builder.Services.AddScoped<AdditionRepo>();
builder.Services.AddScoped<AdditionRegister>();
//builder.Services.AddScoped<AdditionRegisterRepo>();
builder.Services.AddScoped<ProjectHouseChoicesRepo>();
builder.Services.AddScoped<ProjectHouseChoices>();
builder.Services.AddScoped<ProjectMaterialsPicked>();
builder.Services.AddScoped<ReadAllRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

void config(SessionOptions option)
{
    option.IdleTimeout = TimeSpan.FromMinutes(1);
}