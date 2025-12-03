using MiddlewareExample.CustomMiddleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<MyCustomMiddlewareClass>();
 
var app = builder.Build();

//middleware 1
app.Use(async(HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("<p>this is middleware 1</p>");
    await next(context);
});

//middleware 2


app.UseCustomMiddleware();   // i am now using a extention method to call this middleware


//app.UseMiddleware<MyCustomMiddlewareClass>();   //used this previously called from a custom Middleware.


//this thing is replaced with the customMiddleware 

//app.Use(async(HttpContext context, RequestDelegate next) =>
//{
//    await context.Response.WriteAsync("<p>this is middleware 2</p>");
//    await next(context);
//});

//middleware 3
app.Use(async(HttpContext context, RequestDelegate nextAgain) =>
{
    await context.Response.WriteAsync("<p>this is Middleware 3</p>");
    await  nextAgain(context);

});


app.Run(async(HttpContext context) =>
{
    await context.Response.WriteAsync("<p>this is middleware 4</p>");
});

app.Run();
