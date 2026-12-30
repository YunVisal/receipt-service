using Microsoft.AspNetCore.Mvc;
using ReceiptService.Constants;
using ReceiptService.Filters;
using ReceiptService.Infrastructure;
using ReceiptService.Middlewares;
using ReceiptService.Models.DTOs.Base;
using ReceiptService.Repositories;
using ReceiptService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<CustomNotFoundFilter>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid input." : e.ErrorMessage);

            var res = new BaseResponseDto
            {
                Code = ResponseCode.InvalidRequest,
                Message = string.Join(" | ", errors)
            };
            return new BadRequestObjectResult(res);
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("Database"));
builder.Services.AddSingleton<IDatabaseConnectionFactory, DatabaseConnectionFactory>();

builder.Services.AddScoped<IReceiptRepository, ReceiptRepository>();

builder.Services.AddScoped<IReceiptService, ReceiptService.Services.ReceiptService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();
app.Run();