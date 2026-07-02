using SM.API.Extensions;
using SM.Application.Interfaces.General;
using SM.Infra.Mapping;
using SM.Infra.Repositories.General;
using SM.Infra.Seed;
using SM.Infra.Services;

var builder = WebApplication.CreateBuilder(args);

// Services.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenWithJWtAuth();//extension
builder.Services.AddDatabaseConnection(builder);//extension
builder.Services.AddIdentity();//extension
builder.Services.AddScoped<TokenServices>();
builder.Services.AddJwtConfigurations(builder);//extension
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
builder.Services.AddFluentValidatore();//extension
builder.Services.AddAutoMapper(cfg =>
{
      cfg.AddProfile<MappingProfile>();
}, typeof(MappingProfile).Assembly);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
      await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Pipeline.
if (app.Environment.IsDevelopment())
{
      app.UseSwagger();
      app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
