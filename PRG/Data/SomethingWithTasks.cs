using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using PRG.Models;

namespace PRG.Data
{
    internal class SomethingWithTasks : DbContext 
    {
        public DbSet<ToDoTasks> Task { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ToDoTasksDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ToDoTasks>().HasKey(t => t.Id);
            modelBuilder.Entity<ToDoTasks>().Property(t => t.Title).IsRequired().HasMaxLength(30);
            modelBuilder.Entity<ToDoTasks>().Property(t => t.Description).HasMaxLength(200);
            modelBuilder.Entity<ToDoTasks>().Property(t => t.IsCompleted).IsRequired();
        }
    }
}

