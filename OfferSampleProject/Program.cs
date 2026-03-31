using Mapster;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

using Newtonsoft.Json.Converters;

using OfferSampleProject.Core.Dependency.Extensions;
using OfferSampleProject.Core.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Register cross-cutting/core services early
builder.Services.CoreDependencyRegister(builder.Configuration);
builder.Services.LoggerDependencyRegister(builder.Configuration);
builder.Services.ConfigureWebDefaults(builder.Configuration);
builder.Services.CacheDependencyRegister(builder.Configuration);
builder.Services.SchedulingDependencyRegister(builder.Configuration);
builder.Services.AddSwaggerDependency();
builder.Services.MongoDependencyRegister(builder.Configuration);
builder.Services.CoreSecurityDependencyRegister(builder.Configuration);
builder.Services.AddMapster();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register domain/service-level dependencies
builder.Services.AuthenticationDomainDependencyRegister();
builder.Services.UserDomainDependencyRegister();
builder.Services.OfferDomainDependencyRegister();
builder.Services.OfferDomainDependencyRegister();

//builder.Services.AddControllers().AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
//    }).AddNewtonsoftJson();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.Converters.Add(new StringEnumConverter());
    });

var app = builder.Build();

app.Services.Initialize();

// 🔹 App-level init (job, seed, index, hangfire vb.)
app.OfferDomainAppRegister();

// 1️⃣ Environment / developer tools
app.UseDeveloperPipeline();

// 2️⃣ Global exception handling (her şeyi sarmalı)
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// 3️⃣ Request/response logging (correlation id vs)
app.UseMiddleware<RequestResponseLoggingMiddleware>();

// 4️⃣ Security pipeline (auth, cors, headers)
app.ConfigureSecurityPipeline();

// 5️⃣ Endpoint mapping
app.MapControllers();

app.Run();