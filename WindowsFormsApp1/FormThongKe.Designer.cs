namespace WindowsFormsApp1
{
    partial class FormThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.btnMayAnh = new System.Windows.Forms.Button();
            this.btnPhuKien = new System.Windows.Forms.Button();
            this.btnKhachHang = new System.Windows.Forms.Button();
            this.btnPhieuDatCoc = new System.Windows.Forms.Button();
            this.btnPhieuThue = new System.Windows.Forms.Button();
            this.btnPhieuTra = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnCaiDat = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.lblLoaiBaoCao = new System.Windows.Forms.Label();
            this.combobox3 = new System.Windows.Forms.ComboBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.groupBoxOverview = new System.Windows.Forms.GroupBox();
            this.tlpOverview = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxMiddle = new System.Windows.Forms.GroupBox();
            this.tlpMiddle = new System.Windows.Forms.TableLayoutPanel();
            this.panelChartWrapper = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.combobox1 = new System.Windows.Forms.ComboBox();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelTop5Wrapper = new System.Windows.Forms.Panel();
            this.lblTop5Title = new System.Windows.Forms.Label();
            this.combobox2 = new System.Windows.Forms.ComboBox();
            this.DataGirdView = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaMay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenMay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxChiTiet = new System.Windows.Forms.GroupBox();
            this.btnBaoCaoDoanhThu = new System.Windows.Forms.Button();
            this.btnBaoCaoSoLuongMay = new System.Windows.Forms.Button();
            this.DataGirdView1 = new System.Windows.Forms.DataGridView();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoPhieuThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoPhieuTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoanhThuThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhiPhatSinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongDoanhThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTongDoanhThu = new System.Windows.Forms.TextBox();
            this.txtTongSoPhieuThue = new System.Windows.Forms.TextBox();
            this.txtTongSoPhieuTra = new System.Windows.Forms.TextBox();
            this.txtTongKhachHang = new System.Windows.Forms.TextBox();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanelMenu.SuspendLayout();
            this.groupBoxFilter.SuspendLayout();
            this.groupBoxOverview.SuspendLayout();
            this.tlpOverview.SuspendLayout();
            this.groupBoxMiddle.SuspendLayout();
            this.tlpMiddle.SuspendLayout();
            this.panelChartWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.panelTop5Wrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGirdView)).BeginInit();
            this.groupBoxChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGirdView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox3.Controls.Add(this.tableLayoutPanelMenu);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(180, 817);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "TRANG CHỦ";
            // 
            // tableLayoutPanelMenu
            // 
            this.tableLayoutPanelMenu.ColumnCount = 1;
            this.tableLayoutPanelMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMenu.Controls.Add(this.btnTrangChu, 0, 0);
            this.tableLayoutPanelMenu.Controls.Add(this.btnMayAnh, 0, 1);
            this.tableLayoutPanelMenu.Controls.Add(this.btnPhuKien, 0, 2);
            this.tableLayoutPanelMenu.Controls.Add(this.btnKhachHang, 0, 3);
            this.tableLayoutPanelMenu.Controls.Add(this.btnPhieuDatCoc, 0, 4);
            this.tableLayoutPanelMenu.Controls.Add(this.btnPhieuThue, 0, 5);
            this.tableLayoutPanelMenu.Controls.Add(this.btnPhieuTra, 0, 6);
            this.tableLayoutPanelMenu.Controls.Add(this.btnThanhToan, 0, 7);
            this.tableLayoutPanelMenu.Controls.Add(this.btnHoaDon, 0, 8);
            this.tableLayoutPanelMenu.Controls.Add(this.btnThongKe, 0, 9);
            this.tableLayoutPanelMenu.Controls.Add(this.btnCaiDat, 0, 10);
            this.tableLayoutPanelMenu.Controls.Add(this.btnDangXuat, 0, 11);
            this.tableLayoutPanelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMenu.Location = new System.Drawing.Point(3, 19);
            this.tableLayoutPanelMenu.Name = "tableLayoutPanelMenu";
            this.tableLayoutPanelMenu.RowCount = 12;
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanelMenu.Size = new System.Drawing.Size(174, 795);
            this.tableLayoutPanelMenu.TabIndex = 0;
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrangChu.Location = new System.Drawing.Point(5, 3);
            this.btnTrangChu.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(164, 60);
            this.btnTrangChu.TabIndex = 0;
            this.btnTrangChu.Text = "🏠  Trang chủ";
            this.btnTrangChu.UseVisualStyleBackColor = true;
            // 
            // btnMayAnh
            // 
            this.btnMayAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMayAnh.Location = new System.Drawing.Point(5, 69);
            this.btnMayAnh.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnMayAnh.Name = "btnMayAnh";
            this.btnMayAnh.Size = new System.Drawing.Size(164, 60);
            this.btnMayAnh.TabIndex = 1;
            this.btnMayAnh.Text = "📷  Máy ảnh";
            this.btnMayAnh.UseVisualStyleBackColor = true;
            // 
            // btnPhuKien
            // 
            this.btnPhuKien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPhuKien.Location = new System.Drawing.Point(5, 135);
            this.btnPhuKien.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnPhuKien.Name = "btnPhuKien";
            this.btnPhuKien.Size = new System.Drawing.Size(164, 60);
            this.btnPhuKien.TabIndex = 2;
            this.btnPhuKien.Text = "💼  Phụ kiện";
            this.btnPhuKien.UseVisualStyleBackColor = true;
            // 
            // btnKhachHang
            // 
            this.btnKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnKhachHang.Location = new System.Drawing.Point(5, 201);
            this.btnKhachHang.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnKhachHang.Name = "btnKhachHang";
            this.btnKhachHang.Size = new System.Drawing.Size(164, 60);
            this.btnKhachHang.TabIndex = 3;
            this.btnKhachHang.Text = "👥  Khách hàng";
            this.btnKhachHang.UseVisualStyleBackColor = true;
            // 
            // btnPhieuDatCoc
            // 
            this.btnPhieuDatCoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPhieuDatCoc.Location = new System.Drawing.Point(5, 267);
            this.btnPhieuDatCoc.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnPhieuDatCoc.Name = "btnPhieuDatCoc";
            this.btnPhieuDatCoc.Size = new System.Drawing.Size(164, 60);
            this.btnPhieuDatCoc.TabIndex = 4;
            this.btnPhieuDatCoc.Text = "📋  Phiếu đặt cọc";
            this.btnPhieuDatCoc.UseVisualStyleBackColor = true;
            // 
            // btnPhieuThue
            // 
            this.btnPhieuThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPhieuThue.Location = new System.Drawing.Point(5, 333);
            this.btnPhieuThue.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnPhieuThue.Name = "btnPhieuThue";
            this.btnPhieuThue.Size = new System.Drawing.Size(164, 60);
            this.btnPhieuThue.TabIndex = 5;
            this.btnPhieuThue.Text = "📅  Phiếu thuê";
            this.btnPhieuThue.UseVisualStyleBackColor = true;
            // 
            // btnPhieuTra
            // 
            this.btnPhieuTra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPhieuTra.Location = new System.Drawing.Point(5, 399);
            this.btnPhieuTra.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnPhieuTra.Name = "btnPhieuTra";
            this.btnPhieuTra.Size = new System.Drawing.Size(164, 60);
            this.btnPhieuTra.TabIndex = 6;
            this.btnPhieuTra.Text = "🔄  Phiếu trả";
            this.btnPhieuTra.UseVisualStyleBackColor = true;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThanhToan.Location = new System.Drawing.Point(5, 465);
            this.btnThanhToan.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(164, 60);
            this.btnThanhToan.TabIndex = 7;
            this.btnThanhToan.Text = "💵  Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHoaDon.Location = new System.Drawing.Point(5, 531);
            this.btnHoaDon.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Size = new System.Drawing.Size(164, 60);
            this.btnHoaDon.TabIndex = 8;
            this.btnHoaDon.Text = "📄  Hóa đơn";
            this.btnHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThongKe.Location = new System.Drawing.Point(5, 597);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(164, 60);
            this.btnThongKe.TabIndex = 9;
            this.btnThongKe.Text = "📊  Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            // 
            // btnCaiDat
            // 
            this.btnCaiDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaiDat.Location = new System.Drawing.Point(5, 663);
            this.btnCaiDat.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnCaiDat.Name = "btnCaiDat";
            this.btnCaiDat.Size = new System.Drawing.Size(164, 60);
            this.btnCaiDat.TabIndex = 10;
            this.btnCaiDat.Text = "Cài Đặt";
            this.btnCaiDat.UseVisualStyleBackColor = true;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangXuat.Location = new System.Drawing.Point(5, 729);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(164, 63);
            this.btnDangXuat.TabIndex = 11;
            this.btnDangXuat.Text = "🚪  Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilter.Controls.Add(this.lblLoaiBaoCao);
            this.groupBoxFilter.Controls.Add(this.combobox3);
            this.groupBoxFilter.Controls.Add(this.lblTuNgay);
            this.groupBoxFilter.Controls.Add(this.dtpTuNgay);
            this.groupBoxFilter.Controls.Add(this.lblDenNgay);
            this.groupBoxFilter.Controls.Add(this.dtpDenNgay);
            this.groupBoxFilter.Controls.Add(this.btnXemBaoCao);
            this.groupBoxFilter.Controls.Add(this.btnLamMoi);
            this.groupBoxFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxFilter.Location = new System.Drawing.Point(205, 12);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(987, 65);
            this.groupBoxFilter.TabIndex = 1;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Bộ Lọc Thống Kê";
            // 
            // lblLoaiBaoCao
            // 
            this.lblLoaiBaoCao.Location = new System.Drawing.Point(15, 25);
            this.lblLoaiBaoCao.Name = "lblLoaiBaoCao";
            this.lblLoaiBaoCao.Size = new System.Drawing.Size(85, 23);
            this.lblLoaiBaoCao.TabIndex = 0;
            this.lblLoaiBaoCao.Text = "Loại báo cáo:";
            this.lblLoaiBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // combobox3
            // 
            this.combobox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobox3.FormattingEnabled = true;
            this.combobox3.Items.AddRange(new object[] {
            "Tổng doanh thu"});
            this.combobox3.Location = new System.Drawing.Point(105, 25);
            this.combobox3.Name = "combobox3";
            this.combobox3.Size = new System.Drawing.Size(176, 23);
            this.combobox3.TabIndex = 1;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Location = new System.Drawing.Point(339, 22);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(52, 23);
            this.lblTuNgay.TabIndex = 2;
            this.lblTuNgay.Text = "Từ ngày:";
            this.lblTuNgay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(397, 23);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(99, 23);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Location = new System.Drawing.Point(521, 23);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(60, 23);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày:";
            this.lblDenNgay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(586, 23);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(95, 23);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXemBaoCao.Location = new System.Drawing.Point(725, 20);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(131, 32);
            this.btnXemBaoCao.TabIndex = 6;
            this.btnXemBaoCao.Text = "🔍 Xem Báo Cáo";
            this.btnXemBaoCao.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.Location = new System.Drawing.Point(862, 20);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(113, 32);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // groupBoxOverview
            // 
            this.groupBoxOverview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxOverview.Controls.Add(this.tlpOverview);
            this.groupBoxOverview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxOverview.Location = new System.Drawing.Point(205, 83);
            this.groupBoxOverview.Name = "groupBoxOverview";
            this.groupBoxOverview.Size = new System.Drawing.Size(987, 105);
            this.groupBoxOverview.TabIndex = 2;
            this.groupBoxOverview.TabStop = false;
            this.groupBoxOverview.Text = "Tổng Quan";
            // 
            // tlpOverview
            // 
            this.tlpOverview.ColumnCount = 4;
            this.tlpOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.00375F));
            this.tlpOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.99875F));
            this.tlpOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.99875F));
            this.tlpOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.99875F));
            this.tlpOverview.Controls.Add(this.label1, 0, 0);
            this.tlpOverview.Controls.Add(this.label2, 1, 0);
            this.tlpOverview.Controls.Add(this.label3, 2, 0);
            this.tlpOverview.Controls.Add(this.label4, 3, 0);
            this.tlpOverview.Controls.Add(this.txtTongDoanhThu, 0, 1);
            this.tlpOverview.Controls.Add(this.txtTongSoPhieuThue, 1, 1);
            this.tlpOverview.Controls.Add(this.txtTongSoPhieuTra, 2, 1);
            this.tlpOverview.Controls.Add(this.txtTongKhachHang, 3, 1);
            this.tlpOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOverview.Location = new System.Drawing.Point(3, 19);
            this.tlpOverview.Name = "tlpOverview";
            this.tlpOverview.RowCount = 2;
            this.tlpOverview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tlpOverview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOverview.Size = new System.Drawing.Size(981, 83);
            this.tlpOverview.TabIndex = 0;
            // 
            // groupBoxMiddle
            // 
            this.groupBoxMiddle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMiddle.Controls.Add(this.tlpMiddle);
            this.groupBoxMiddle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxMiddle.Location = new System.Drawing.Point(205, 194);
            this.groupBoxMiddle.Name = "groupBoxMiddle";
            this.groupBoxMiddle.Size = new System.Drawing.Size(987, 280);
            this.groupBoxMiddle.TabIndex = 3;
            this.groupBoxMiddle.TabStop = false;
            this.groupBoxMiddle.Text = "Phân Tích Dữ Liệu";
            // 
            // tlpMiddle
            // 
            this.tlpMiddle.ColumnCount = 2;
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMiddle.Controls.Add(this.panelChartWrapper, 0, 0);
            this.tlpMiddle.Controls.Add(this.panelTop5Wrapper, 1, 0);
            this.tlpMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMiddle.Location = new System.Drawing.Point(3, 19);
            this.tlpMiddle.Name = "tlpMiddle";
            this.tlpMiddle.RowCount = 1;
            this.tlpMiddle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMiddle.Size = new System.Drawing.Size(981, 258);
            this.tlpMiddle.TabIndex = 0;
            // 
            // panelChartWrapper
            // 
            this.panelChartWrapper.Controls.Add(this.lblChartTitle);
            this.panelChartWrapper.Controls.Add(this.combobox1);
            this.panelChartWrapper.Controls.Add(this.chartDoanhThu);
            this.panelChartWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartWrapper.Location = new System.Drawing.Point(3, 3);
            this.panelChartWrapper.Name = "panelChartWrapper";
            this.panelChartWrapper.Size = new System.Drawing.Size(484, 252);
            this.panelChartWrapper.TabIndex = 0;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.Location = new System.Drawing.Point(3, 3);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(120, 23);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Biểu đồ doanh thu:";
            this.lblChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // combobox1
            // 
            this.combobox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.combobox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobox1.Items.AddRange(new object[] {
            "Ngày",
            "Tháng",
            "Năm"});
            this.combobox1.Location = new System.Drawing.Point(331, 3);
            this.combobox1.Name = "combobox1";
            this.combobox1.Size = new System.Drawing.Size(150, 23);
            this.combobox1.TabIndex = 1;
            // 
            // chartDoanhThu
            // 
            this.chartDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(3, 32);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Doanh thu (VNĐ)";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(478, 217);
            this.chartDoanhThu.TabIndex = 2;
            // 
            // panelTop5Wrapper
            // 
            this.panelTop5Wrapper.Controls.Add(this.lblTop5Title);
            this.panelTop5Wrapper.Controls.Add(this.combobox2);
            this.panelTop5Wrapper.Controls.Add(this.DataGirdView);
            this.panelTop5Wrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTop5Wrapper.Location = new System.Drawing.Point(493, 3);
            this.panelTop5Wrapper.Name = "panelTop5Wrapper";
            this.panelTop5Wrapper.Size = new System.Drawing.Size(485, 252);
            this.panelTop5Wrapper.TabIndex = 1;
            // 
            // lblTop5Title
            // 
            this.lblTop5Title.Location = new System.Drawing.Point(3, 3);
            this.lblTop5Title.Name = "lblTop5Title";
            this.lblTop5Title.Size = new System.Drawing.Size(150, 23);
            this.lblTop5Title.TabIndex = 0;
            this.lblTop5Title.Text = "Thống kê Top 5 máy:";
            this.lblTop5Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // combobox2
            // 
            this.combobox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.combobox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobox2.FormattingEnabled = true;
            this.combobox2.Items.AddRange(new object[] {
            "Máy thuê nhiều nhất",
            "Máy thuê ít nhất"});
            this.combobox2.Location = new System.Drawing.Point(331, 3);
            this.combobox2.Name = "combobox2";
            this.combobox2.Size = new System.Drawing.Size(150, 23);
            this.combobox2.TabIndex = 2;
            // 
            // DataGirdView
            // 
            this.DataGirdView.AllowUserToAddRows = false;
            this.DataGirdView.AllowUserToDeleteRows = false;
            this.DataGirdView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataGirdView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGirdView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGirdView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colMaMay,
            this.colTenMay,
            this.colSoLuongThue});
            this.DataGirdView.Location = new System.Drawing.Point(3, 32);
            this.DataGirdView.Name = "DataGirdView";
            this.DataGirdView.ReadOnly = true;
            this.DataGirdView.Size = new System.Drawing.Size(479, 217);
            this.DataGirdView.TabIndex = 1;
            // 
            // colSTT
            // 
            this.colSTT.FillWeight = 40F;
            this.colSTT.HeaderText = "STT";
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colMaMay
            // 
            this.colMaMay.FillWeight = 80F;
            this.colMaMay.HeaderText = "Mã máy";
            this.colMaMay.Name = "colMaMay";
            this.colMaMay.ReadOnly = true;
            // 
            // colTenMay
            // 
            this.colTenMay.FillWeight = 150F;
            this.colTenMay.HeaderText = "Tên máy";
            this.colTenMay.Name = "colTenMay";
            this.colTenMay.ReadOnly = true;
            // 
            // colSoLuongThue
            // 
            this.colSoLuongThue.HeaderText = "Số lượng thuê";
            this.colSoLuongThue.Name = "colSoLuongThue";
            this.colSoLuongThue.ReadOnly = true;
            // 
            // groupBoxChiTiet
            // 
            this.groupBoxChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxChiTiet.Controls.Add(this.btnBaoCaoDoanhThu);
            this.groupBoxChiTiet.Controls.Add(this.btnBaoCaoSoLuongMay);
            this.groupBoxChiTiet.Controls.Add(this.DataGirdView1);
            this.groupBoxChiTiet.Controls.Add(this.btnXuatExcel);
            this.groupBoxChiTiet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxChiTiet.Location = new System.Drawing.Point(205, 480);
            this.groupBoxChiTiet.Name = "groupBoxChiTiet";
            this.groupBoxChiTiet.Size = new System.Drawing.Size(987, 349);
            this.groupBoxChiTiet.TabIndex = 4;
            this.groupBoxChiTiet.TabStop = false;
            this.groupBoxChiTiet.Text = "Chi Tiết Doanh Thu";
            // 
            // btnBaoCaoDoanhThu
            // 
            this.btnBaoCaoDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaoCaoDoanhThu.Location = new System.Drawing.Point(632, 310);
            this.btnBaoCaoDoanhThu.Name = "btnBaoCaoDoanhThu";
            this.btnBaoCaoDoanhThu.Size = new System.Drawing.Size(105, 32);
            this.btnBaoCaoDoanhThu.TabIndex = 2;
            this.btnBaoCaoDoanhThu.Text = "BC Doanh Thu";
            this.btnBaoCaoDoanhThu.UseVisualStyleBackColor = true;
            // 
            // btnBaoCaoSoLuongMay
            // 
            this.btnBaoCaoSoLuongMay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaoCaoSoLuongMay.Location = new System.Drawing.Point(747, 310);
            this.btnBaoCaoSoLuongMay.Name = "btnBaoCaoSoLuongMay";
            this.btnBaoCaoSoLuongMay.Size = new System.Drawing.Size(105, 32);
            this.btnBaoCaoSoLuongMay.TabIndex = 3;
            this.btnBaoCaoSoLuongMay.Text = "BC Số Lượng";
            this.btnBaoCaoSoLuongMay.UseVisualStyleBackColor = true;
            // 
            // DataGirdView1
            // 
            this.DataGirdView1.AllowUserToAddRows = false;
            this.DataGirdView1.AllowUserToDeleteRows = false;
            this.DataGirdView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataGirdView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGirdView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGirdView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNgay,
            this.colSoPhieuThue,
            this.colSoPhieuTra,
            this.colDoanhThuThue,
            this.colPhiPhatSinh,
            this.colTongDoanhThu});
            this.DataGirdView1.Location = new System.Drawing.Point(15, 25);
            this.DataGirdView1.Name = "DataGirdView1";
            this.DataGirdView1.ReadOnly = true;
            this.DataGirdView1.Size = new System.Drawing.Size(957, 275);
            this.DataGirdView1.TabIndex = 0;
            // 
            // colNgay
            // 
            this.colNgay.HeaderText = "Ngày";
            this.colNgay.Name = "colNgay";
            this.colNgay.ReadOnly = true;
            // 
            // colSoPhieuThue
            // 
            this.colSoPhieuThue.HeaderText = "Số phiếu thuê";
            this.colSoPhieuThue.Name = "colSoPhieuThue";
            this.colSoPhieuThue.ReadOnly = true;
            // 
            // colSoPhieuTra
            // 
            this.colSoPhieuTra.HeaderText = "Số phiếu trả";
            this.colSoPhieuTra.Name = "colSoPhieuTra";
            this.colSoPhieuTra.ReadOnly = true;
            // 
            // colDoanhThuThue
            // 
            this.colDoanhThuThue.HeaderText = "Doanh thu thuê (đ)";
            this.colDoanhThuThue.Name = "colDoanhThuThue";
            this.colDoanhThuThue.ReadOnly = true;
            // 
            // colPhiPhatSinh
            // 
            this.colPhiPhatSinh.HeaderText = "Phí phát sinh (đ)";
            this.colPhiPhatSinh.Name = "colPhiPhatSinh";
            this.colPhiPhatSinh.ReadOnly = true;
            // 
            // colTongDoanhThu
            // 
            this.colTongDoanhThu.HeaderText = "Tổng doanh thu (đ)";
            this.colTongDoanhThu.Name = "colTongDoanhThu";
            this.colTongDoanhThu.ReadOnly = true;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcel.Location = new System.Drawing.Point(862, 310);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(110, 32);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = " Excel Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tổng Doanh Thu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(248, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(239, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tổng Số Phiếu Thuê";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(493, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(239, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tổng Số Phiếu Trả";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(738, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(240, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tổng Khách Hàng";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTongDoanhThu
            // 
            this.txtTongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTongDoanhThu.Location = new System.Drawing.Point(3, 28);
            this.txtTongDoanhThu.Multiline = true;
            this.txtTongDoanhThu.Name = "txtTongDoanhThu";
            this.txtTongDoanhThu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTongDoanhThu.Size = new System.Drawing.Size(239, 52);
            this.txtTongDoanhThu.TabIndex = 4;
            // 
            // txtTongSoPhieuThue
            // 
            this.txtTongSoPhieuThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTongSoPhieuThue.Location = new System.Drawing.Point(248, 28);
            this.txtTongSoPhieuThue.Multiline = true;
            this.txtTongSoPhieuThue.Name = "txtTongSoPhieuThue";
            this.txtTongSoPhieuThue.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTongSoPhieuThue.Size = new System.Drawing.Size(239, 52);
            this.txtTongSoPhieuThue.TabIndex = 5;
            // 
            // txtTongSoPhieuTra
            // 
            this.txtTongSoPhieuTra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTongSoPhieuTra.Location = new System.Drawing.Point(493, 28);
            this.txtTongSoPhieuTra.Multiline = true;
            this.txtTongSoPhieuTra.Name = "txtTongSoPhieuTra";
            this.txtTongSoPhieuTra.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTongSoPhieuTra.Size = new System.Drawing.Size(239, 52);
            this.txtTongSoPhieuTra.TabIndex = 6;
            // 
            // txtTongKhachHang
            // 
            this.txtTongKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTongKhachHang.Location = new System.Drawing.Point(738, 28);
            this.txtTongKhachHang.Multiline = true;
            this.txtTongKhachHang.Name = "txtTongKhachHang";
            this.txtTongKhachHang.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTongKhachHang.Size = new System.Drawing.Size(240, 52);
            this.txtTongKhachHang.TabIndex = 7;
            // 
            // FormThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 841);
            this.Controls.Add(this.groupBoxChiTiet);
            this.Controls.Add(this.groupBoxMiddle);
            this.Controls.Add(this.groupBoxOverview);
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.groupBox3);
            this.Name = "FormThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý - Báo cáo thống kê";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanelMenu.ResumeLayout(false);
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxOverview.ResumeLayout(false);
            this.tlpOverview.ResumeLayout(false);
            this.tlpOverview.PerformLayout();
            this.groupBoxMiddle.ResumeLayout(false);
            this.tlpMiddle.ResumeLayout(false);
            this.panelChartWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.panelTop5Wrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DataGirdView)).EndInit();
            this.groupBoxChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DataGirdView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMenu;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btnMayAnh;
        private System.Windows.Forms.Button btnPhuKien;
        private System.Windows.Forms.Button btnKhachHang;
        private System.Windows.Forms.Button btnPhieuDatCoc;
        private System.Windows.Forms.Button btnPhieuThue;
        private System.Windows.Forms.Button btnPhieuTra;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnCaiDat;
        private System.Windows.Forms.Button btnDangXuat;

        private System.Windows.Forms.GroupBox groupBoxFilter;
        private System.Windows.Forms.Label lblLoaiBaoCao;
        private System.Windows.Forms.ComboBox combobox3;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.GroupBox groupBoxOverview;
        private System.Windows.Forms.TableLayoutPanel tlpOverview;

        private System.Windows.Forms.GroupBox groupBoxMiddle;
        private System.Windows.Forms.TableLayoutPanel tlpMiddle;
        private System.Windows.Forms.Panel panelChartWrapper;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.ComboBox combobox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;

        private System.Windows.Forms.Panel panelTop5Wrapper;
        private System.Windows.Forms.Label lblTop5Title;
        private System.Windows.Forms.ComboBox combobox2;
        private System.Windows.Forms.DataGridView DataGirdView;

        private System.Windows.Forms.GroupBox groupBoxChiTiet;
        private System.Windows.Forms.DataGridView DataGirdView1;
        private System.Windows.Forms.Button btnBaoCaoDoanhThu;
        private System.Windows.Forms.Button btnBaoCaoSoLuongMay;
        private System.Windows.Forms.Button btnXuatExcel;


        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaMay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoPhieuThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoPhieuTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoanhThuThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhiPhatSinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongDoanhThu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTongDoanhThu;
        private System.Windows.Forms.TextBox txtTongSoPhieuThue;
        private System.Windows.Forms.TextBox txtTongSoPhieuTra;
        private System.Windows.Forms.TextBox txtTongKhachHang;
    }
}