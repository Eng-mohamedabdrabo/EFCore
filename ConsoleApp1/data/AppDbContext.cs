using ConsoleApp1.Models.Airline;
using ConsoleApp1.Models.ITI;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Stud_Course> Stud_Courses { get; set; }
    public DbSet<Course_Instructor> Course_Instructors { get; set; }

    public DbSet<Aircraft> Aircrafts { get; set; }
    public DbSet<Airline> Airlines { get; set; }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new StudentConfiguration());
        modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
        modelBuilder.ApplyConfiguration(new InstructorConfiguration());
        

        modelBuilder.ApplyConfiguration(new AircraftConfiguration());
        modelBuilder.ApplyConfiguration(new AirlineConfiguration());
    }
}
