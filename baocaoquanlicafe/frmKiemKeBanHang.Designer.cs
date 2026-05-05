namespace baocaoquanlicafe
{
    partial class frmKiemKeBanHang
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpLocDK = new System.Windows.Forms.GroupBox();
            this.cboCalamViec = new System.Windows.Forms.ComboBox();
            this.lblCa = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblNgay = new System.Windows.Forms.Label();
            this.grpThongKe = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txtTongHoaDon = new System.Windows.Forms.TextBox();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colGio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpLocDK.SuspendLayout();
            this.grpThongKe.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblTieuDe.Location = new System.Drawing.Point(12, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(296, 26);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Kiểm kê bán hàng trong ngày";
            // 
            // grpLocDK
            // 
            this.grpLocDK.Controls.Add(this.cboCalamViec);
            this.grpLocDK.Controls.Add(this.lblCa);
            this.grpLocDK.Controls.Add(this.dateTimePicker1);
            this.grpLocDK.Controls.Add(this.lblNgay);
            this.grpLocDK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.grpLocDK.Location = new System.Drawing.Point(17, 50);
            this.grpLocDK.Name = "grpLocDK";
            this.grpLocDK.Size = new System.Drawing.Size(771, 100);
            this.grpLocDK.TabIndex = 2;
            this.grpLocDK.TabStop = false;
            this.grpLocDK.Text = "ĐIỀU KIỆN LỌC";
            // 
            // cboCalamViec
            // 
            this.cboCalamViec.FormattingEnabled = true;
            this.cboCalamViec.Location = new System.Drawing.Point(522, 39);
            this.cboCalamViec.Name = "cboCalamViec";
            this.cboCalamViec.Size = new System.Drawing.Size(121, 28);
            this.cboCalamViec.TabIndex = 3;
            this.cboCalamViec.Text = "Tất cả ca";
            // 
            // lblCa
            // 
            this.lblCa.AutoSize = true;
            this.lblCa.Location = new System.Drawing.Point(423, 42);
            this.lblCa.Name = "lblCa";
            this.lblCa.Size = new System.Drawing.Size(93, 20);
            this.lblCa.TabIndex = 2;
            this.lblCa.Text = "Ca làm việc:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(123, 41);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(266, 26);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // lblNgay
            // 
            this.lblNgay.AutoSize = true;
            this.lblNgay.Location = new System.Drawing.Point(68, 42);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(49, 20);
            this.lblNgay.TabIndex = 0;
            this.lblNgay.Text = "Ngày:";
            // 
            // grpThongKe
            // 
            this.grpThongKe.Controls.Add(this.textBox3);
            this.grpThongKe.Controls.Add(this.textBox2);
            this.grpThongKe.Controls.Add(this.txtTongHoaDon);
            this.grpThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.grpThongKe.Location = new System.Drawing.Point(17, 175);
            this.grpThongKe.Name = "grpThongKe";
            this.grpThongKe.Size = new System.Drawing.Size(771, 113);
            this.grpThongKe.TabIndex = 3;
            this.grpThongKe.TabStop = false;
            this.grpThongKe.Text = "THỐNG KÊ NHANH";
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.textBox3.Location = new System.Drawing.Point(535, 44);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(198, 44);
            this.textBox3.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.textBox2.Location = new System.Drawing.Point(286, 44);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(203, 44);
            this.textBox2.TabIndex = 1;
            // 
            // txtTongHoaDon
            // 
            this.txtTongHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.txtTongHoaDon.Location = new System.Drawing.Point(33, 44);
            this.txtTongHoaDon.Name = "txtTongHoaDon";
            this.txtTongHoaDon.Size = new System.Drawing.Size(201, 44);
            this.txtTongHoaDon.TabIndex = 0;
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.dataGridView1);
            this.grpDanhSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhSach.Location = new System.Drawing.Point(17, 305);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(771, 133);
            this.grpDanhSach.TabIndex = 4;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "DANH SÁCH HÓA ĐƠN TRONG NGÀY";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGio,
            this.colMaHD,
            this.colSoLuong,
            this.colTongTien,
            this.colTrangThai});
            this.dataGridView1.Location = new System.Drawing.Point(6, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(759, 52);
            this.dataGridView1.TabIndex = 0;
            // 
            // colGio
            // 
            this.colGio.HeaderText = "Giờ";
            this.colGio.Name = "colGio";
            // 
            // colMaHD
            // 
            this.colMaHD.HeaderText = "Mã HĐ";
            this.colMaHD.Name = "colMaHD";
            // 
            // colSoLuong
            // 
            this.colSoLuong.HeaderText = "SL SP";
            this.colSoLuong.Name = "colSoLuong";
            // 
            // colTongTien
            // 
            this.colTongTien.HeaderText = "Tổng Tiền";
            this.colTongTien.Name = "colTongTien";
            this.colTongTien.Width = 200;
            // 
            // colTrangThai
            // 
            this.colTrangThai.HeaderText = "Trạng Thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Width = 200;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnLamMoi.Location = new System.Drawing.Point(23, 471);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(111, 33);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnDong
            // 
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Location = new System.Drawing.Point(140, 471);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(111, 33);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            // 
            // frmKiemKeBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 529);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.grpThongKe);
            this.Controls.Add(this.grpLocDK);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmKiemKeBanHang";
            this.Text = "Kiểm kê bán hàng trong ngày";
            this.grpLocDK.ResumeLayout(false);
            this.grpLocDK.PerformLayout();
            this.grpThongKe.ResumeLayout(false);
            this.grpThongKe.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpLocDK;
        private System.Windows.Forms.ComboBox cboCalamViec;
        private System.Windows.Forms.Label lblCa;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.GroupBox grpThongKe;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtTongHoaDon;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
    }
}

