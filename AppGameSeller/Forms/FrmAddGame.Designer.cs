namespace AppGameSeller.Forms
{
    partial class FrmAddGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtGameName = new TextBox();
            label3 = new Label();
            numPrice = new NumericUpDown();
            label4 = new Label();
            cboGenre = new ComboBox();
            txtDescription = new TextBox();
            label5 = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(143, 32);
            label1.Name = "label1";
            label1.Size = new Size(188, 30);
            label1.TabIndex = 0;
            label1.Text = "THÊM GAME MỚI";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 88);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 1;
            label2.Text = "1. Tên game: ";
            label2.Click += label2_Click;
            // 
            // txtGameName
            // 
            txtGameName.Location = new Point(105, 85);
            txtGameName.Name = "txtGameName";
            txtGameName.Size = new Size(316, 23);
            txtGameName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 138);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 3;
            label3.Text = "2. Giá tiền: ";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(105, 136);
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(100, 23);
            numPrice.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 185);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 5;
            label4.Text = "3. Thể loại:";
            // 
            // cboGenre
            // 
            cboGenre.FormattingEnabled = true;
            cboGenre.Items.AddRange(new object[] { "Hành động", "Chiến thuật", "Thể thao", "Thế giới mở", "Soul-like", "Puzzle", "Sinh tồn", "Nhịp điệu" });
            cboGenre.Location = new Point(105, 185);
            cboGenre.Name = "cboGenre";
            cboGenre.Size = new Size(156, 23);
            cboGenre.TabIndex = 6;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(105, 225);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(316, 130);
            txtDescription.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 228);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 7;
            label5.Text = "4. Mô tả:";
            label5.Click += label5_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(346, 382);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 9;
            btnSave.Text = "LƯU GAME";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FrmAddGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 450);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(label5);
            Controls.Add(cboGenre);
            Controls.Add(label4);
            Controls.Add(numPrice);
            Controls.Add(label3);
            Controls.Add(txtGameName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAddGame";
            Text = "FrmAddGame";
            Load += FrmAddGame_Load;
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtGameName;
        private Label label3;
        private NumericUpDown numPrice;
        private Label label4;
        private ComboBox cboGenre;
        private TextBox txtDescription;
        private Label label5;
        private Button btnSave;
    }
}