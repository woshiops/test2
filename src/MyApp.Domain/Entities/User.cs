using System;
using System.Collections.Generic;

namespace MyApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public UserProfile? Profile { get; set; }
        public ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
