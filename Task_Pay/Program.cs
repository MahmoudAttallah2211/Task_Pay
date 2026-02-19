using PaymobSubscriptionTask.Services;
using TASK_Pay.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<PaymobSettings>(builder.Configuration.GetSection("Paymob"));
var paymobConfig = builder.Configuration.GetSection("Paymob").Get<PaymobSettings>();

builder.Services.AddHttpClient<PaymobService>();

//builder.Services.AddSingleton(paymobConfig);

//builder.Services.AddScoped<PaymobService>();

builder.Services.AddHttpClient();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();