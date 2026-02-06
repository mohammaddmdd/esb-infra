using Core.Paya.DataCaptureService.DataContext;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Collections.Concurrent;
using System.Reflection;

namespace Core.Paya.DataCaptureService
{
    public class Startup
    {
        private DataCaptureContext _context;

        private IConfiguration _configuration;
        private IMemoryCache _memoryCache;
        private IRequestWorker _requestWorker;
        ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers().AddJsonOptions(jsonOptions =>
            {
                jsonOptions.JsonSerializerOptions.PropertyNamingPolicy = null;
            });
            //.AddNewtonsoftJson(options =>
            //      options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            //);
            services.AddCors(options =>
            {
                options.AddPolicy("AllowOrigin", builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });
        }
        public void Configure(IApplicationBuilder app,
                              IWebHostEnvironment env,
                              IMemoryCache memoryCache,
                              IInitiateActiveMq initiateActiveMq,
                              IServiceProvider services,
                              NodeControlManager nodeControlManager,
                              NodeControlUnitConfiguration nodeControlUnitConfiguration)
        {

            _memoryCache = memoryCache;
            var configurationRoot = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false)
                .Build();

            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
            nodeControlManager.InitNode(NodeType.Dcs, QueueExecutorZoneManager.Deserialize("Dcs"), appVersion, nodeControlUnitConfiguration, initiateActiveMq);
            nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Http, "Http");

            //app.UseStaticFiles(new StaticFileOptions
            //{
            //    FileProvider = new PhysicalFileProvider(
            //        Path.Combine(env.ContentRootPath, "LandingPage")),
            //    RequestPath = "/LandingPage"
            //});

            initiateActiveMq.Init();

            app.UseDeveloperExceptionPage();
            app.UseRouting();
            app.UseCors();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("DCS Application Running!!!");
                });
                endpoints.MapControllers();
            });
        }
    }
}
