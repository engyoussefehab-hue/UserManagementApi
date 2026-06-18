var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ---- CUSTOM MIDDLEWARE FOR LOGGING REQUIREMENT ----
app.Use(async (context, next) =>
{
    Console.WriteLine($"[LOG] Incoming Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"[LOG] Outgoing Response Status: {context.Response.StatusCode}");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();