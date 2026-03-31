using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using StateApi.Persistance;
using StateApi.Services;
using TaskApp.Web.Endpoints;

namespace TaskApp.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext"));
            });

            builder.Services
                .AddScoped<StateService>();

            builder.Services.AddCors(option =>
            {
                option.AddDefaultPolicy(policyBuilder =>
                {
                    policyBuilder
                    .WithOrigins("https://localhost:7147")
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithHeaders(HeaderNames.ContentType, HeaderNames.ContentLength, HeaderNames.ContentEncoding, HeaderNames.AccessControlAllowOrigin);
                });
            });
            var app = builder.Build();

            app.UseCors(option =>
            {
                option.AllowAnyHeader();
                option.AllowAnyMethod();
                option.AllowAnyOrigin();
            });

            //WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            RouteGroupBuilder apiGroup = app.MapGroup("api");

            apiGroup.MapStateEndpoints();

            app.MapGet("/", () => $"Running in {app.Environment.EnvironmentName} right now.");

            app.Run();

        }
    }
}
