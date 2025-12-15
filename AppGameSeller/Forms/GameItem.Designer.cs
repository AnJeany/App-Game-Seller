namespace AppGameSeller.Forms
{
    partial class GameItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picCover = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            btnBuy = new Button();
            ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
            SuspendLayout();
            // 
            // picCover
            // 
            picCover.Location = new Point(3, 3);
            picCover.Name = "picCover";
            picCover.Size = new Size(144, 96);
            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            picCover.TabIndex = 0;
            picCover.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(33, 114);
            lblName.Name = "lblName";
            lblName.Size = new Size(73, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Game Name";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(47, 138);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(40, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "$99.99";
            lblPrice.Click += lblPrice_Click;
            // 
            // btnBuy
            // 
            btnBuy.Cursor = Cursors.Hand;
            btnBuy.Location = new Point(31, 156);
            btnBuy.Name = "btnBuy";
            btnBuy.Size = new Size(75, 23);
            btnBuy.TabIndex = 3;
            btnBuy.Text = "Mua";
            btnBuy.UseVisualStyleBackColor = true;
            btnBuy.Click += btnBuy_Click;
            // 
            // GameItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnBuy);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(picCover);
            Name = "GameItem";
            Size = new Size(150, 200);
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picCover;
        private Label lblName;
        private Label lblPrice;
        private Button btnBuy;
    }
}
