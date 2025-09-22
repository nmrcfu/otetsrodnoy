using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VadimKornienkoWork.Models;

namespace VadimKornienkoWork.Data
{
    public class AppDataContext : DbContext
    {
        private readonly string _connectionString;

        public AppDataContext(string? connectionString = null)
        {
            _connectionString = connectionString
                ?? @"Server=YOUR_SERVER_NAME;Database=VadimKornienkoWorkDB;Trusted_Connection=True;MultipleActiveResultSets=true";
        }

        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Worker> Workers { get; set; } = null!;
        public DbSet<Inventory> Inventory { get; set; } = null!;
        public DbSet<Record> Records { get; set; } = null!;
    }
}