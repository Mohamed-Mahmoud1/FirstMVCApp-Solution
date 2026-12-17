using FirstMVCApp.CustomMiddlewares;
using FirstMVCApp.Models;

namespace FirstMVCApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddControllers();
            //builder.Services.AddMvc();
            //builder.Services.AddMvcCore();

            var app = builder.Build();
            app.UseMiddleware<RequestTimingMiddleWare>();

            app.Use(async (context, next) =>
            {
                //Request
                Console.WriteLine("Hye");
                //Call Next MiddleWare
                await next.Invoke();
                //Response
                Console.WriteLine("Bye");
            });

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            //app.MapControllerRoute(
            //    name: "shop",
            //    pattern: "shop/getbyid/{id?}",
            //    defaults: new
            //    {
            //        controller = "Product",
            //        action = "GetProductById"
                    
            //    });
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();


            app.Run();
        }
    }
}
