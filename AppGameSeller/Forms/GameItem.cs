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
    public partial class GameItem : UserControl
    {
        public Game CurrentGame { get; private set; }
        public GameItem()
        {
            InitializeComponent();
        }
        public void SetData(Game game)
        {
            CurrentGame = game;

            // Gán thông tin lên giao diện
            lblName.Text = game.Name;
            lblPrice.Text = game.Price > 0 ? $"${game.Price}" : "Free";

            // Xử lý ảnh (Nếu chưa có ảnh thật thì bỏ qua hoặc hiện ảnh lỗi)
            // Tạm thời ta chưa xử lý ảnh để tránh lỗi, sẽ làm sau
            picCover.BackColor = Color.Gray;
        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Bạn vừa chọn game: {CurrentGame.Name}");
        }
    }
}
