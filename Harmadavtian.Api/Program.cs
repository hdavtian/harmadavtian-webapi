var builder = WebApplication.CreateBuilder(args);

// --- CORS: allow your Angular site(s) ---
var allowedOrigins = new[]
{
    "https://harmadavtian.com",
    "https://www.harmadavtian.com"
};
builder.Services.AddCors(o =>
    o.AddPolicy("ui", p => p.WithOrigins(allowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod())
);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger (enable in all envs, optional)
app.UseSwagger();
app.UseSwaggerUI();

// HTTPS + CORS
app.UseHttpsRedirection();
app.UseCors("ui");

// Auth (add later if needed)
//app.UseAuthorization();

// Map controllers
app.MapControllers();

// Simple health endpoint for Azure/custom domain checks
app.MapGet("/healthz", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }));

app.Run();
