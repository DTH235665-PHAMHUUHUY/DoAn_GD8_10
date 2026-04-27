namespace QuanLyVatLieuXayDung.Forms
{
    partial class frmDoiMatKhau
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
            label3 = new Label();
            label4 = new Label();
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhan = new TextBox();
            btnDoiMatKhau = new Button();
            btnHuyBo = new Button();
            chkHienThi = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(89, 22);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(274, 25);
            label1.TabIndex = 17;
            label1.Text = "ĐỔI MẬT KHẨU TÀI KHOẢN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(29, 80);
            label2.Name = "label2";
            label2.Size = new Size(82, 17);
            label2.TabIndex = 18;
            label2.Text = "Mật khẩu củ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.Location = new Point(20, 120);
            label3.Name = "label3";
            label3.Size = new Size(91, 17);
            label3.TabIndex = 19;
            label3.Text = "Mật khẩu mới:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.Location = new Point(47, 160);
            label4.Name = "label4";
            label4.Size = new Size(64, 17);
            label4.TabIndex = 20;
            label4.Text = "Xác nhận:";
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Location = new Point(138, 77);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.PasswordChar = '*';
            txtMatKhauCu.Size = new Size(225, 23);
            txtMatKhauCu.TabIndex = 21;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(138, 117);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PasswordChar = '*';
            txtMatKhauMoi.Size = new Size(225, 23);
            txtMatKhauMoi.TabIndex = 22;
            // 
            // txtXacNhan
            // 
            txtXacNhan.Location = new Point(138, 157);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.PasswordChar = '*';
            txtXacNhan.Size = new Size(225, 23);
            txtXacNhan.TabIndex = 23;
            // 
            // btnDoiMatKhau
            // 
            btnDoiMatKhau.Location = new Point(96, 237);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(114, 29);
            btnDoiMatKhau.TabIndex = 24;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = true;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(281, 237);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(82, 29);
            btnHuyBo.TabIndex = 25;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // chkHienThi
            // 
            chkHienThi.AutoSize = true;
            chkHienThi.BackColor = Color.Transparent;
            chkHienThi.Location = new Point(259, 198);
            chkHienThi.Name = "chkHienThi";
            chkHienThi.Size = new Size(104, 19);
            chkHienThi.TabIndex = 26;
            chkHienThi.Text = "Hiện mật khẩu";
            chkHienThi.UseVisualStyleBackColor = false;
            chkHienThi.CheckedChanged += chkHienThi_CheckedChanged;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Nền1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1525, 642);
            Controls.Add(chkHienThi);
            Controls.Add(btnHuyBo);
            Controls.Add(btnDoiMatKhau);
            Controls.Add(txtXacNhan);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDoiMatKhau";
            Text = "frmDoiMatKhau";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhan;
        private Button btnDoiMatKhau;
        private Button btnHuyBo;
        private CheckBox chkHienThi;
    }
}