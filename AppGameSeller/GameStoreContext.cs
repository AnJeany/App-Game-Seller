using AppGameSeller.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppGameSeller
{
    public class GameStoreContext : DbContext
    {
        // Khai báo các bảng sẽ có trong Database
        public DbSet<User> Users { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Library> Libraries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // CẤU HÌNH CHUỖI KẾT NỐI (CONNECTION STRING)
            // Thay "Server=..." bằng tên Server của bạn. 
            // Nếu dùng SQL Server mặc định cài trên máy thì thường là: "Data Source=.;Initial Catalog=GameStoreDB;Integrated Security=True;TrustServerCertificate=True"
            // Dấu chấm (.) nghĩa là localhost.

            optionsBuilder.UseSqlServer("Data Source=LAPTOP-RG9FOKDP\\SQLEXPRESS;Initial Catalog=GameStoreDB;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
