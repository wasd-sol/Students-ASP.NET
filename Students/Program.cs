using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source = databaseStudents.db");
    }
}

class Program
{
    public static void Main(string[] args)
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        db.SaveChanges();

        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.MapPost("/add", async (HttpRequest request) =>
        {
            var form = await request.ReadFormAsync();

            var name = form["name"].ToString();
            var ageStr = form["age"].ToString();
            var gradeStr = form["grade"].ToString();

            if (string.IsNullOrWhiteSpace(name))
                return Results.BadRequest("Поле 'name' обязательно.");

            if (!int.TryParse(ageStr, out var age))
                return Results.BadRequest("Поле 'age' должно быть числом.");

            var student = new Student
            {
                Name = name,
                Age = age
            };

            db.Students.Add(student);
            db.SaveChanges();

            // redirect to main page
            return Results.Redirect("/");
        });

        app.MapGet("/hello", () => db.Students.ToList());

            app.Run();
    }
}

