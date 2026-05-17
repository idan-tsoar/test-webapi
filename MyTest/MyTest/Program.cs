using MyTest.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();  // ← add
builder.Services.AddSwaggerGen();            // ← add

var app = builder.Build();

app.UseSwagger();       // ← add
app.UseSwaggerUI();     // ← add

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();