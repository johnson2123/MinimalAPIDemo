using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TangyAPI.Data;
using TangyAPI.Models;
using TangyAPI.Models.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDbContext>(option=>
option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.CreateMap<Category, CategoryDTO>().ReverseMap();
    cfg.CreateMap<CategoryCreateDTO, Category>()
    .ForMember(dest => dest.Id, opt => opt.Ignore())
    .ForMember(dest => dest.AddedDate, opt => opt.Ignore());
    cfg.CreateMap<CategoryUpdateDTO, Category>()
    .ForMember(dest => dest.Id, opt => opt.Ignore())
    .ForMember(dest => dest.AddedDate, opt => opt.Ignore());


});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapOpenApi();

app.MapScalarApiReference();


app.MapGet("/api/categories", async (ApplicationDbContext db) =>
{
    var categories = await db.Categories.ToListAsync();
    return Results.Ok(categories);
}).WithName("GetAllCategories");

app.MapGet("api/categories/{id}", async(int id, ApplicationDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Retrieving category with ID: {catergoryId}", id);
    var category = await db.Categories.FirstOrDefaultAsync(u=>u.Id==id);
    if (category == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(category);
}).WithName("GetCategoryById");

app.MapPost("api/categories", async (CategoryCreateDTO categoryCreateDto, ApplicationDbContext db, IMapper mapper) =>
{
    var category = mapper.Map<Category>(categoryCreateDto);
    category.AddedDate = DateTime.Now;
    db.Categories.Add(category);
    await db.SaveChangesAsync();
    var categoryDTO = mapper.Map<CategoryDTO>(category);
    return Results.CreatedAtRoute("GetCategoryById", new { Id = category.Id }, categoryDTO);

}).WithName("CreateCategory").Accepts<CategoryCreateDTO>("application/json")
.Produces<CategoryDTO>(StatusCodes.Status201Created)
.ProducesProblem(StatusCodes.Status400BadRequest);



app.UseHttpsRedirection();

app.Run();

