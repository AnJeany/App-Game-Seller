namespace AppGameSeller
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            cboGenreFilter = new ComboBox();
            label2 = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            btnOpenAdmin = new Button();
            flowPanelGames = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(cboGenreFilter);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnOpenAdmin);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 49);
            panel1.TabIndex = 0;
            // 
            // cboGenreFilter
            // 
            cboGenreFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGenreFilter.FormattingEnabled = true;
            cboGenreFilter.Items.AddRange(new object[] { "Tất cả", "Hành động", "Phiêu lưu", "Thế giới mở", "Puzzle" });
            cboGenreFilter.Location = new Point(395, 14);
            cboGenreFilter.Name = "cboGenreFilter";
            cboGenreFilter.Size = new Size(170, 23);
            cboGenreFilter.TabIndex = 4;
            cboGenreFilter.SelectedIndexChanged += cboGenreFilter_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(337, 18);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 3;
            label2.Text = "Thể loại:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(79, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(238, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 17);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 1;
            label1.Text = "Tìm kiếm:";
            // 
            // btnOpenAdmin
            // 
            btnOpenAdmin.Location = new Point(645, 14);
            btnOpenAdmin.Name = "btnOpenAdmin";
            btnOpenAdmin.Size = new Size(75, 23);
            btnOpenAdmin.TabIndex = 0;
            btnOpenAdmin.Text = "Admin Page";
            btnOpenAdmin.UseVisualStyleBackColor = true;
            btnOpenAdmin.Click += btnOpenAdmin_Click;
            // 
            // flowPanelGames
            // 
            flowPanelGames.Location = new Point(12, 80);
            flowPanelGames.Name = "flowPanelGames";
            flowPanelGames.Size = new Size(776, 358);
            flowPanelGames.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowPanelGames);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnOpenAdmin;
        private FlowLayoutPanel flowPanelGames;
        private ComboBox cboGenreFilter;
        private Label label2;
        private TextBox txtSearch;
        private Label label1;
    }
}
