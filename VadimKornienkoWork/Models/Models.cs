using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VadimKornienkoWork.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<User> Users { get; set; } = new List<User>();
        public override string ToString() => Name;
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        public override string ToString() => $"{FullName} ({Username}) — {Role?.Name}";
    }

    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Record> Records { get; set; } = new List<Record>();
        public override string ToString() => Name;
    }

    public class Worker
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public override string ToString() => $"{Name} — {Position}";
    }

    public class Inventory
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public override string ToString() => $"{Title} × {Quantity}";
    }

    public class Record
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public Room? Room { get; set; }
        public override string ToString() => $"{Date:yyyy-MM-dd} — {Note}";
    }
}
