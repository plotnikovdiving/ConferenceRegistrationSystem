
using UserRequestsSystem.Repositories;
using UserRequestsSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IRequestRepository, JsonRequestRepository>();
builder.Services.AddSingleton<IRequestService, RequestService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
