using AppGameSeller.Forms;

namespace AppGameSeller
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGamesToUI();
        }

        private void LoadGamesToUI()
        {
            flowPanelGames.Controls.Clear();

            using (var context = new GameStoreContext())
            {
                // 1. Lấy danh sách game ban đầu (chưa lọc)
                // Lưu ý: Dùng AsQueryable để chưa chạy câu lệnh SQL ngay, tối ưu tốc độ
                var query = context.Games.AsQueryable();

                // 2. Lọc theo Tên (Nếu ô tìm kiếm có chữ)
                string keyword = txtSearch.Text.Trim(); // Giả sử bạn đặt tên ô tìm kiếm là txtSearch
                if (!string.IsNullOrEmpty(keyword))
                {
                    // Tìm những game mà tên có chứa từ khóa (không phân biệt hoa thường)
                    query = query.Where(g => g.Name.Contains(keyword));
                }

                // 3. Lọc theo Thể loại (Nếu không chọn "Tất cả")
                if (cboGenreFilter.SelectedIndex > 0) // Index 0 là chữ "Tất cả"
                {
                    string selectedGenre = cboGenreFilter.SelectedItem.ToString();
                    query = query.Where(g => g.Genre == selectedGenre);
                }

                // 4. Lúc này mới thực sự chạy xuống SQL lấy dữ liệu về
                var listGames = query.ToList();

                // 5. Tạo thẻ game (Giống y hệt code cũ)
                foreach (var game in listGames)
                {
                    GameItem item = new GameItem();
                    item.SetData(game);
                    flowPanelGames.Controls.Add(item);
                }
            }
        }
        private void btnOpenAdmin_Click(object sender, EventArgs e)
        {
            FrmAddGame frm = new FrmAddGame();
            frm.ShowDialog(); // ShowDialog để bắt buộc đóng form con mới quay lại form cha được

            // Sau khi thêm xong thì load lại danh sách
            LoadGamesToUI();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadGamesToUI(); // Gõ chữ -> Load lại ngay
        }

        private void cboGenreFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGamesToUI(); // Chọn thể loại -> Load lại ngay
        }
    }
}
