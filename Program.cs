using _2MG3_2Erronka_WebOrriaAPI;
using _2MG3_2Erronka_WebOrriaAPI.Repositorioak;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5056");

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var konexioKatea =
    builder.Configuration.GetConnectionString("JatetxeaDb")
    ?? "Server=localhost;Port=3306;Database=2mg3_2erronka;Uid=admin;Pwd=2Taldea2;";

NHibernateHelper.Hasieratu(konexioKatea);

builder.Services.AddSingleton(NHibernateHelper.SessionFactory);
builder.Services.AddTransient<ProduktuaRepository>();
builder.Services.AddTransient<MotaRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.UseMiddleware<NHibernateSessionMiddleware>();
app.MapControllers();

app.Run();
