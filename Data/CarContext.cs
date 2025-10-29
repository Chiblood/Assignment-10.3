using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Assignment_10._3.Models;
using Assignment_10._3.Data;

namespace Assignment_10._3.Data
{
    // DbContext for managing Car entities
    internal class CarContext : DbContext
    {
        public DbSet<Car> Cars { get; set; } // Table for Car entities

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("" +
                                "data source=JACKSDESKTOP\\TAYLORPRACTICE" +
                                ";initial catalog=CarsDB;" +
                                ";integrated security=True;" +
                                "encrypt=False;" +
                                "trustservercertificate=True;" +
                                "MultipleActiveResultSets=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(
                new Car { VIN = "1HGBH41JXMN109186", Make = "Toyota", Model = "Camry", Year = 2020 },
                new Car { VIN = "2T1BURHE3JC123456", Make = "Honda", Model = "Accord", Year = 2021 },
                new Car { VIN = "5YJSA1E14HF123789", Make = "Ford", Model = "Mustang", Year = 2022 }
            );
        }
    }
}
