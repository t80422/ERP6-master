using ERP6.Models;
using ERP6.Repositories;
using ERP6.Repositories.Bou10;
using ERP6.Repositories.Bou20;
using ERP6.Repositories.Customer;
using ERP6.Repositories.In20;
using ERP6.Repositories.Out10;
using ERP6.Repositories.Out20;
using ERP6.Repositories.Phase20;
using ERP6.Repositories.Stock10;
using ERP6.Repositories.StockType;
using ERP6.Repositories.USERS;
using ERP6.Services;
using ERP6.Services.Out;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace ERP6
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<Controllers.AjaxsController>();

            services.AddControllersWithViews();

            // 注入 DbContext
            string ConnectString = Configuration.GetConnectionString("ERPContext");
            services.AddDbContext<EEPEF01Context>(options =>
                options.UseSqlServer(ConnectString));

            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            //20221202WEI_A
            services.AddMvc();
            services.AddSession(options =>
            {
                options.Cookie.Name = "mywebsite";
                options.IdleTimeout = TimeSpan.FromMinutes(60);

            });
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //20221202WEI_B


            services.AddSingleton(
                HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.BasicLatin,
                UnicodeRanges.CjkUnifiedIdeographs }));

            services.Configure<FormOptions>(options =>
            {
                options.ValueCountLimit = 5000; // 5000 items max
                options.ValueLengthLimit = 1024 * 1024 * 100; // 100MB max len form data
            });

            // 註冊泛型 Repository
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // 註冊具體的 Repository
            services.AddScoped<IIn20Rep, In20Rep>();
            services.AddScoped<IPhase20Rep,Phase20Rep>();
            services.AddScoped<IStock10Rep, Stock10Rep>();
            services.AddScoped<ICustomerRep, CustomerRep>();
            services.AddScoped<IIn10Rep, In10Rep>();
            services.AddScoped<IInVo10Rep, InVo10Rep>();
            services.AddScoped<IIPay10Rep, IPay10Rep>();
            services.AddScoped<IOut10Rep, Out10Rep>();
            services.AddScoped<IOut20Rep, Out20Rep>();
            services.AddScoped<IOut30Rep, Out30Rep>();
            services.AddScoped<IOut40Rep, Out40Rep>();
            services.AddScoped<IPCheck10Rep, PCheck10Rep>();
            services.AddScoped<IPCheck30Rep, PCheck30Rep>();
            services.AddScoped<IPur10Rep, Pur10Rep>();
            services.AddScoped<IVendorRep, VendorRep>();
            services.AddScoped<IAccno10Rep, Accno10Rep>();
            services.AddScoped<IPepo10Rep, PePo10Rep>();
            services.AddScoped<IAreaRep, AreaRep>();
            services.AddScoped<IPriceTypeRep, PriceTypeRep>();
            services.AddScoped<IUserRep, UsersRep>();
            services.AddScoped<IBou10Rep, Bou10Rep>();
            services.AddScoped<IBou20Rep, Bou20Rep>();
            services.AddScoped<IStockTypeRep, StockTypeRep>();

            // 註冊 Service
            services.AddScoped<IOut3040Service, Out3040Service>();
            services.AddScoped<IVendorService, VendorService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOutService, OutService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseDeveloperExceptionPage();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            //20221202WEI_A
            app.UseSession();
            //20221202WEI_B

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Login}/{action=Index}/{id?}");
            });

        }
    }
}
