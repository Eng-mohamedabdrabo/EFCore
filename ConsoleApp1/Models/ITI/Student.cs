using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;

namespace ConsoleApp1.Models.ITI
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.FName).IsRequired().HasMaxLength(50);
            builder.Property(s => s.LName).IsRequired().HasMaxLength(50);
            builder.Property(s => s.Address).HasMaxLength(100);
        }
    }

    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string FName { get; set; }

        [Required, MaxLength(50)]
        public string LName { get; set; }

        public int Age { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public int Dep_Id { get; set; }
    }

}
