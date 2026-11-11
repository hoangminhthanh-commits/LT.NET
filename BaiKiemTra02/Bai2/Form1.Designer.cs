namespace Bai2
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            menuSystem = new ToolStripMenuItem();
            mnuOpenFile = new ToolStripMenuItem();
            mnuSaveReport = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            mnuImportCSV = new ToolStripMenuItem();
            mnuExportCSV = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlTren = new TableLayoutPanel();
            pnlThemThongTin = new TableLayoutPanel();
            pnlThongTin = new TableLayoutPanel();
            txtPrice = new TextBox();
            lblProductId = new Label();
            lblProductName = new Label();
            lblCategory = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            txtProductId = new TextBox();
            txtProductName = new TextBox();
            cboCategory = new ComboBox();
            numQuantity = new NumericUpDown();
            pnlNutBam = new TableLayoutPanel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            pnlAnh = new TableLayoutPanel();
            btnChooseImage = new Button();
            picProductImage = new PictureBox();
            pnlHienThi = new Panel();
            statusStrip1 = new StatusStrip();
            lblTotalQuantity = new ToolStripStatusLabel();
            lblTotalValue = new ToolStripStatusLabel();
            lblTime = new ToolStripStatusLabel();
            dgvProducts = new DataGridView();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlTren.SuspendLayout();
            pnlThemThongTin.SuspendLayout();
            pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            pnlNutBam.SuspendLayout();
            pnlAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlHienThi.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuSystem, toolsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(983, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuSystem
            // 
            menuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuOpenFile, mnuSaveReport, mnuExit });
            menuSystem.Name = "menuSystem";
            menuSystem.Size = new Size(70, 24);
            menuSystem.Text = "System";
            // 
            // mnuOpenFile
            // 
            mnuOpenFile.Name = "mnuOpenFile";
            mnuOpenFile.Size = new Size(172, 26);
            mnuOpenFile.Text = "Open File";
            // 
            // mnuSaveReport
            // 
            mnuSaveReport.Name = "mnuSaveReport";
            mnuSaveReport.Size = new Size(172, 26);
            mnuSaveReport.Text = "Save Report";
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(172, 26);
            mnuExit.Text = "Exit";
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuImportCSV, mnuExportCSV });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(58, 24);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // mnuImportCSV
            // 
            mnuImportCSV.Name = "mnuImportCSV";
            mnuImportCSV.Size = new Size(167, 26);
            mnuImportCSV.Text = "Import CSV";
            // 
            // mnuExportCSV
            // 
            mnuExportCSV.Name = "mnuExportCSV";
            mnuExportCSV.Size = new Size(167, 26);
            mnuExportCSV.Text = "Export CSV";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(983, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(pnlTren, 0, 0);
            tableLayoutPanel1.Controls.Add(pnlHienThi, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 53);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 43.92857F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 56.07143F));
            tableLayoutPanel1.Size = new Size(983, 560);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // pnlTren
            // 
            pnlTren.ColumnCount = 2;
            pnlTren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64.8925247F));
            pnlTren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.10747F));
            pnlTren.Controls.Add(pnlThemThongTin, 0, 0);
            pnlTren.Controls.Add(pnlAnh, 1, 0);
            pnlTren.Dock = DockStyle.Fill;
            pnlTren.Location = new Point(3, 3);
            pnlTren.Name = "pnlTren";
            pnlTren.RowCount = 1;
            pnlTren.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlTren.Size = new Size(977, 240);
            pnlTren.TabIndex = 0;
            // 
            // pnlThemThongTin
            // 
            pnlThemThongTin.ColumnCount = 1;
            pnlThemThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlThemThongTin.Controls.Add(pnlThongTin, 0, 0);
            pnlThemThongTin.Controls.Add(pnlNutBam, 0, 1);
            pnlThemThongTin.Dock = DockStyle.Fill;
            pnlThemThongTin.Location = new Point(3, 3);
            pnlThemThongTin.Name = "pnlThemThongTin";
            pnlThemThongTin.RowCount = 2;
            pnlThemThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 77.23881F));
            pnlThemThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 22.7611942F));
            pnlThemThongTin.Size = new Size(627, 234);
            pnlThemThongTin.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            pnlThongTin.ColumnCount = 4;
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            pnlThongTin.Controls.Add(txtPrice, 3, 0);
            pnlThongTin.Controls.Add(lblProductId, 0, 0);
            pnlThongTin.Controls.Add(lblProductName, 0, 1);
            pnlThongTin.Controls.Add(lblCategory, 0, 2);
            pnlThongTin.Controls.Add(lblPrice, 2, 0);
            pnlThongTin.Controls.Add(lblQuantity, 2, 1);
            pnlThongTin.Controls.Add(txtProductId, 1, 0);
            pnlThongTin.Controls.Add(txtProductName, 1, 1);
            pnlThongTin.Controls.Add(cboCategory, 1, 2);
            pnlThongTin.Controls.Add(numQuantity, 3, 1);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(3, 3);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.RowCount = 3;
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.Size = new Size(621, 174);
            pnlThongTin.TabIndex = 0;
            // 
            // txtPrice
            // 
            txtPrice.Dock = DockStyle.Fill;
            txtPrice.Location = new Point(437, 3);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(181, 27);
            txtPrice.TabIndex = 7;
            // 
            // lblProductId
            // 
            lblProductId.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(20, 0);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(101, 58);
            lblProductId.TabIndex = 0;
            lblProductId.Text = "Mã sản phẩm:";
            // 
            // lblProductName
            // 
            lblProductName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(18, 58);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(103, 58);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Tên sản phẩm:";
            // 
            // lblCategory
            // 
            lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(13, 116);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(108, 58);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Loại sản phẩm:";
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(366, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(65, 58);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Đơn giá:";
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(359, 58);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(72, 58);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Số lượng:";
            // 
            // txtProductId
            // 
            txtProductId.Dock = DockStyle.Fill;
            txtProductId.Location = new Point(127, 3);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(180, 27);
            txtProductId.TabIndex = 5;
            // 
            // txtProductName
            // 
            txtProductName.Dock = DockStyle.Fill;
            txtProductName.Location = new Point(127, 61);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(180, 27);
            txtProductName.TabIndex = 6;
            // 
            // cboCategory
            // 
            cboCategory.Dock = DockStyle.Fill;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(127, 119);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(180, 28);
            cboCategory.TabIndex = 8;
            // 
            // numQuantity
            // 
            numQuantity.Dock = DockStyle.Fill;
            numQuantity.Location = new Point(437, 61);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(181, 27);
            numQuantity.TabIndex = 9;
            // 
            // pnlNutBam
            // 
            pnlNutBam.ColumnCount = 4;
            pnlNutBam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlNutBam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlNutBam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlNutBam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlNutBam.Controls.Add(btnClear, 3, 0);
            pnlNutBam.Controls.Add(btnDelete, 2, 0);
            pnlNutBam.Controls.Add(btnUpdate, 1, 0);
            pnlNutBam.Controls.Add(btnAdd, 0, 0);
            pnlNutBam.Dock = DockStyle.Fill;
            pnlNutBam.Location = new Point(3, 183);
            pnlNutBam.Name = "pnlNutBam";
            pnlNutBam.RowCount = 1;
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlNutBam.Size = new Size(621, 48);
            pnlNutBam.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.Location = new Point(475, 3);
            btnClear.Margin = new Padding(10, 3, 10, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(136, 42);
            btnClear.TabIndex = 3;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Location = new Point(320, 3);
            btnDelete.Margin = new Padding(10, 3, 10, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Location = new Point(165, 3);
            btnUpdate.Margin = new Padding(10, 3, 10, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(135, 42);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Location = new Point(10, 3);
            btnAdd.Margin = new Padding(10, 3, 10, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(135, 42);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // pnlAnh
            // 
            pnlAnh.ColumnCount = 1;
            pnlAnh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlAnh.Controls.Add(btnChooseImage, 0, 1);
            pnlAnh.Controls.Add(picProductImage, 0, 0);
            pnlAnh.Dock = DockStyle.Fill;
            pnlAnh.Location = new Point(636, 3);
            pnlAnh.Name = "pnlAnh";
            pnlAnh.RowCount = 2;
            pnlAnh.RowStyles.Add(new RowStyle(SizeType.Percent, 84.32836F));
            pnlAnh.RowStyles.Add(new RowStyle(SizeType.Percent, 15.6716413F));
            pnlAnh.Size = new Size(338, 234);
            pnlAnh.TabIndex = 1;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnChooseImage.Location = new Point(122, 200);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(94, 31);
            btnChooseImage.TabIndex = 1;
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.UseVisualStyleBackColor = true;
            // 
            // picProductImage
            // 
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.Location = new Point(50, 3);
            picProductImage.Margin = new Padding(50, 3, 50, 3);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(238, 191);
            picProductImage.TabIndex = 2;
            picProductImage.TabStop = false;
            // 
            // pnlHienThi
            // 
            pnlHienThi.Controls.Add(statusStrip1);
            pnlHienThi.Controls.Add(dgvProducts);
            pnlHienThi.Dock = DockStyle.Fill;
            pnlHienThi.Location = new Point(3, 249);
            pnlHienThi.Name = "pnlHienThi";
            pnlHienThi.Size = new Size(977, 308);
            pnlHienThi.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTotalQuantity, lblTotalValue, lblTime });
            statusStrip1.Location = new Point(0, 282);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(977, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTotalQuantity
            // 
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(120, 20);
            lblTotalQuantity.Text = "Tổng số lượng: 0";
            // 
            // lblTotalValue
            // 
            lblTotalValue.Margin = new Padding(50, 4, 0, 2);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(164, 20);
            lblTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
            // 
            // lblTime
            // 
            lblTime.Margin = new Padding(50, 4, 0, 2);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(132, 20);
            lblTime.Text = "Thời gian: 00:00:00";
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 0);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(977, 308);
            dgvProducts.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(983, 613);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            pnlTren.ResumeLayout(false);
            pnlThemThongTin.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            pnlNutBam.ResumeLayout(false);
            pnlAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlHienThi.ResumeLayout(false);
            pnlHienThi.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStrip toolStrip1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel pnlTren;
        private Panel pnlHienThi;
        private ToolStripMenuItem menuSystem;
        private ToolStripMenuItem mnuOpenFile;
        private ToolStripMenuItem mnuSaveReport;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem mnuImportCSV;
        private ToolStripMenuItem mnuExportCSV;
        private TableLayoutPanel pnlThemThongTin;
        private TableLayoutPanel pnlThongTin;
        private TableLayoutPanel pnlNutBam;
        private TableLayoutPanel pnlAnh;
        private TextBox txtPrice;
        private Label lblProductId;
        private Label lblProductName;
        private Label lblCategory;
        private Label lblPrice;
        private Label lblQuantity;
        private TextBox txtProductId;
        private TextBox txtProductName;
        private ComboBox cboCategory;
        private NumericUpDown numQuantity;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnChooseImage;
        private PictureBox picProductImage;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTotalQuantity;
        private ToolStripStatusLabel lblTotalValue;
        private ToolStripStatusLabel lblTime;
        private DataGridView dgvProducts;
        private System.Windows.Forms.Timer timer1;
    }
}
