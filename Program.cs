using System.Reflection;
using mini_ecormmerce_api.Data;
using mini_ecormmerce_api.Services.Implementations;
using mini_ecormmerce_api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opts =>
{
    opts.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = " v1",
        Title = "Mini Ecommerce API",
        TermsOfService = new Uri("https://minishop.biz/terms"),
        Description = "A simple API for managing products and placing orders.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Email = "minishop@shop.com",
            Name = "Mini Shop Contact",
            Url = new Uri("https://minishop.biz")
        },
        License = new Microsoft.OpenApi.Models.OpenApiLicense { Name = "Mini Shop Licence", Url = new Uri("https://licencemini.shop") },
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    opts.IncludeXmlComments(xmlPath, true);
});

// Make database connection
string connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Unable to retrieve 'Default' connection string");
builder.Services.AddSqlServer<ShopDbContext>(connectionString, sq => sq.EnableRetryOnFailure(3));


// Add services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
