using AppGameSeller.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AppGameSeller.Forms
{
    public partial class FrmAddGame : Form
    {
        public FrmAddGame()
        {
            InitializeComponent();
        }

        private void FrmAddGame_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu nhập vào có trống không?
            if (string.IsNullOrWhiteSpace(txtGameName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên game!", "Cảnh báo");
                return;
            }

            // 2. Tạo đối tượng Game mới từ dữ liệu trên Form
            Game newGame = new Game()
            {
                Name = txtGameName.Text,
                Price = numPrice.Value,
                Genre = cboGenre.Text,
                Description = txtDescription.Text,

                // Tạm thời để dữ liệu giả cho 2 cái này để test trước
                ImagePath = "default.png",
                ExecutablePath = "Game.exe"
            };

            // 3. Mở kết nối Database và Lưu
            try
            {
                // Dùng 'using' để đảm bảo kết nối tự đóng sau khi dùng xong (tránh tốn tài nguyên)
                using (var context = new GameStoreContext())
                {
                    context.Games.Add(newGame); // Thêm vào danh sách chờ
                    context.SaveChanges();      // Lệnh này mới thực sự ghi xuống SQL Server
                }

                MessageBox.Show("Thêm game thành công!", "Thông báo");

                // Xóa trắng các ô nhập để nhập cái tiếp theo
                txtGameName.Clear();
                txtDescription.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }
    }
}

