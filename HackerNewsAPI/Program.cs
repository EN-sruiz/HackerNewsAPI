using HackerNewsAPI.Models.Options;
using HackerNewsAPI.Repositories;
using HackerNewsAPI.Repositories.Interfaces;
using HackerNewsAPI.Services;
using HackerNewsAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

//Add Cache 
builder.Services.AddMemoryCache();

//Add Repos
builder.Services.AddTransient<IStoryRepository, StoryRepository>();

//Add Services
builder.Services.AddTransient<IStoryService, StoryService>();

//Add Options
builder.Services.Configure<UrlOptions>(builder.Configuration.GetSection(nameof(UrlOptions)));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


//Allow cors free for now 
string CorsURL = builder.Configuration.GetValue<string>("UrlOptions:CorsURL");
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        b =>
        {
            b.AllowAnyMethod().AllowAnyHeader();
            b.WithOrigins(builder.Configuration.GetValue<string>("UrlOptions:CorsURL"));
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   
}

//Apply cors
app.UseCors("CorsPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();