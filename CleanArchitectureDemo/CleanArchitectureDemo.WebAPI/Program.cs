//using Microsoft.AspNetCore.Builder;

//var builder = WebApplication.CreateBuilder(args);

//// Add EF Core
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//// MediatR
//builder.Services.AddMediatR(cfg =>
//    cfg.RegisterServicesFromAssembly(typeof(CleanArchitectureDemo.Application.Commands.CreateProductCommand).Assembly));

//// FluentValidation
//builder.Services.AddScoped<IValidator<ProductDto>, ProductDtoValidator>();

//// Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddControllers();
//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseAuthorization();
//app.MapControllers();
//app.Run();
