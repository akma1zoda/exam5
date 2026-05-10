using Infrastucture.Data;
using Infrastucture.Interfaces;
using Infrastucture.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<DataContext>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IGroupService, GroupService>();           
builder.Services.AddScoped<ITimeTableService, TimeTableService>();   
builder.Services.AddScoped<IProgressBookService, ProgressBookService>(); 
builder.Services.AddScoped<IStudentGroupService, StudentGroupService>();
builder.Services.AddOpenApi();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapControllers();
app.Run();


