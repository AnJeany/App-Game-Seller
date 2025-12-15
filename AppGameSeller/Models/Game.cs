using System;
using System.Collections.Generic;
using System.Text;

namespace AppGameSeller.Models
{
    public class Game
    {
        public int GameId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Genre { get; set; } = string.Empty; // Thể loại
        public string ImagePath { get; set; } = string.Empty; // Đường dẫn ảnh
        public string ExecutablePath { get; set; } = string.Empty; // Đường dẫn file chạy game
    }
}
