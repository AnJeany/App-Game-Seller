using System;
using System.Collections.Generic;
using System.Text;

namespace AppGameSeller.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Sẽ mã hóa sau
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // User hoặc Admin

        // Quan hệ: Một User có nhiều game trong thư viện
        public ICollection<Library> Libraries { get; set; }
    }
}
