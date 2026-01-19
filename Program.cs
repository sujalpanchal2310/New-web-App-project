
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

// --- Profile ---
const string name = "Sujal Panchal";
const string role = "L1 Support Engineer";
const string blurb = "I’m passionate about technology, troubleshooting, and helping users get unstuck quickly.";

app.MapGet("/", (HttpContext ctx) =>
{
    var html = $@"<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>{name} — Introduction</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;600;700&display=swap" rel="stylesheet">
  <link rel="stylesheet" href="/css/site.css">
</head>
<body>
  <main class="container">
    <section class="card">
      <div class="tag">Hello 👋</div>
      <h1>I'm {name}</h1>
      <h2>{role}</h2>
      <p class="lead">{blurb}</p>

      <div class="grid">
        <div class="pill">Customer-focused</div>
        <div class="pill">Problem solver</div>
        <div class="pill">Team player</div>
      </div>

      <div class="actions">
        <a class="btn primary" href="#" onclick="alert('Thanks for visiting, have a great day!')">Say Hi</a>
        <a class="btn" href="mailto:someone@example.com">Contact</a>
      </div>
    </section>

    <footer>
      <small>© {DateTime.UtcNow:yyyy} {name}. Built with ASP.NET Core.</small>
    </footer>
  </main>
</body>
</html>";
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/health", () => Results.Ok("OK"));

app.Run();
