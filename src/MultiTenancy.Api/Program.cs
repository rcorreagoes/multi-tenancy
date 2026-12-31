using MultiTenancy.Api;
using MultiTenancy.Api.Endpoints;
using MultiTenancy.Application;
using MultiTenancy.Application.Comum;
using MultiTenancy.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantAtual, TenantDoToken>();
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorDeErros>();

builder.Services.AddOpenApi(o => o.AddAutenticacaoBearer());

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(o => o.AddPreferredSecuritySchemes(OpenApiBearer.Esquema));
}

app.MapEmpresas();
app.MapUsuarios();
app.MapProdutos();

await app.Services.MigrarBancosAsync();
await app.RunAsync();
