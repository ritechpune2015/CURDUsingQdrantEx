using CURDUsingQdrantEx.Services;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(new QdrantClient(
host: "localhost",port: 6334));
builder.Services.AddScoped<QdrantService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
