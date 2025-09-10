namespace ASPTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");//Default
            //app.MapGet("/{name}", async context =>
            //{
            //    //var Name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello:{context.Request.RouteValues["name"]}");
            //});

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Movies}/{action=Index}/{id:int?}"
                );
            app.Run();
        }
    }
}
