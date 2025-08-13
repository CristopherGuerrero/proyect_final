using Microsoft.EntityFrameworkCore;
using MyGram.Data;
using MyGram.Models;
using MyGram.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MyGramDbContext>(opt => opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IPostService, PostService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/posts", async (IPostService svc) => await svc.GetAllPosts());
app.MapPost("/api/posts", async (IPostService svc, Post p) => await svc.AddPost(p));
app.MapGet("/api/analysis", async (IPostService svc) => await svc.AnalyzePosts());

app.Run();
