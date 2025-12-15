using System;
using System.Collections.Generic;
using System.Text;

namespace AppGameSeller.Models
{
    public class Library
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } // Khóa ngoại

        public int GameId { get; set; }
        public Game Game { get; set; } // Khóa ngoại

        public DateTime PurchaseDate { get; set; } = DateTime.Now;
    }
}
