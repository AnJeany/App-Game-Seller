using AppGameSeller.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace AppGameSeller.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }


        private void txtLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text; // Pass chưa mã hóa

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (var context = new GameStoreContext())
            {
                // Mã hóa pass người dùng vừa nhập để so sánh với pass trong DB
                string passwordHash = HashPassword(password);

                // Tìm xem có ai trùng Tên và trùng PassHash không
                var user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == passwordHash);

                if (user != null)
                {
                    // Đăng nhập thành công!
                    Session.CurrentUser = user; // Lưu lại phiên làm việc

                    MessageBox.Show($"Xin chào, {user.Username}!", "Thành công");

                    // Mở trang chủ (Form1)
                    Form1 frmStore = new Form1();
                    this.Hide(); // Ẩn form đăng nhập đi
                    frmStore.ShowDialog();
                    this.Close(); // Đóng hẳn ứng dụng khi thoát Store
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return;

            using (var context = new GameStoreContext())
            {
                // Kiểm tra xem tên này đã ai dùng chưa
                if (context.Users.Any(u => u.Username == username))
                {
                    MessageBox.Show("Tên đăng nhập này đã tồn tại!", "Cảnh báo");
                    return;
                }

                // Tạo user mới
                User newUser = new User()
                {
                    Username = username,
                    Password = HashPassword(password), // Nhớ mã hóa trước khi lưu!
                    Email = "", // Tạm để trống
                    Role = "User"
                };

                context.Users.Add(newUser);
                context.SaveChanges();

                MessageBox.Show("Đăng ký thành công! Hãy đăng nhập ngay.", "Thông báo");
            }
        }
    }
}

