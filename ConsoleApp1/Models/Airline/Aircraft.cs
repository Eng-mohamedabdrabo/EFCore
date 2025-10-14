using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class Aircraft
    {
        [Key]
        public int Id { get; set; }

        public int Capacity { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        [MaxLength(50)]
        public string Maj_Pilot { get; set; }

        [MaxLength(50)]
        public string Assistant { get; set; }

        [MaxLength(50)]
        public string Host1 { get; set; }

        [MaxLength(50)]
        public string Host2 { get; set; }

        public int AL_Id { get; set; }
    }

    public class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
    {
        public void Configure(EntityTypeBuilder<Aircraft> builder)
        {
            builder.ToTable("Aircrafts");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Model).HasMaxLength(50);
            builder.Property(a => a.Maj_Pilot).HasMaxLength(50);
            builder.Property(a => a.Assistant).HasMaxLength(50);
            builder.Property(a => a.Host1).HasMaxLength(50);
            builder.Property(a => a.Host2).HasMaxLength(50);
        }
    }

}
