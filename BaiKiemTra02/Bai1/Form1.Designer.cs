namespace Bai1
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
            pnlMain = new TableLayoutPanel();
            pnlTop = new TableLayoutPanel();
            pnlThongTin = new TableLayoutPanel();
            txtDeviceName = new TextBox();
            txtPrice = new TextBox();
            lblId = new Label();
            lblName = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblCategory = new Label();
            txtDeviceId = new TextBox();
            numQuantity = new NumericUpDown();
            cboCategory = new ComboBox();
            pnlNutBam = new TableLayoutPanel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            pnlBottom = new Panel();
            dgvDevices = new DataGridView();
            errorProvider1 = new ErrorProvider(components);
            pnlMain.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            pnlNutBam.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlMain.Controls.Add(pnlTop, 0, 0);
            pnlMain.Controls.Add(pnlBottom, 0, 1);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.RowCount = 2;
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 28.2191772F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 71.78082F));
            pnlMain.Size = new Size(1077, 730);
            pnlMain.TabIndex = 0;
            // 
            // pnlTop
            // 
            pnlTop.ColumnCount = 2;
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.70869F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.291317F));
            pnlTop.Controls.Add(pnlThongTin, 0, 0);
            pnlTop.Controls.Add(pnlNutBam, 1, 0);
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Location = new Point(3, 3);
            pnlTop.Name = "pnlTop";
            pnlTop.RowCount = 1;
            pnlTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlTop.Size = new Size(1071, 200);
            pnlTop.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            pnlThongTin.ColumnCount = 4;
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlThongTin.Controls.Add(txtDeviceName, 1, 1);
            pnlThongTin.Controls.Add(txtPrice, 3, 0);
            pnlThongTin.Controls.Add(lblId, 0, 0);
            pnlThongTin.Controls.Add(lblName, 0, 1);
            pnlThongTin.Controls.Add(lblPrice, 2, 0);
            pnlThongTin.Controls.Add(lblQuantity, 2, 1);
            pnlThongTin.Controls.Add(lblCategory, 0, 2);
            pnlThongTin.Controls.Add(txtDeviceId, 1, 0);
            pnlThongTin.Controls.Add(numQuantity, 3, 1);
            pnlThongTin.Controls.Add(cboCategory, 1, 2);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(3, 3);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.RowCount = 3;
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            pnlThongTin.Size = new Size(762, 194);
            pnlThongTin.TabIndex = 0;
            // 
            // txtDeviceName
            // 
            txtDeviceName.Dock = DockStyle.Fill;
            txtDeviceName.Location = new Point(193, 67);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(184, 27);
            txtDeviceName.TabIndex = 8;
            // 
            // txtPrice
            // 
            txtPrice.Dock = DockStyle.Fill;
            txtPrice.Location = new Point(573, 3);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(186, 27);
            txtPrice.TabIndex = 7;
            // 
            // lblId
            // 
            lblId.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblId.AutoSize = true;
            lblId.Location = new Point(103, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(84, 64);
            lblId.TabIndex = 0;
            lblId.Text = "Mã thiết bị:";
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblName.AutoSize = true;
            lblName.Location = new Point(101, 64);
            lblName.Name = "lblName";
            lblName.Size = new Size(86, 64);
            lblName.TabIndex = 2;
            lblName.Tag = "";
            lblName.Text = "Tên thiết bị:";
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(502, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(65, 64);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "Đơn giá:";
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(469, 64);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(98, 64);
            lblQuantity.TabIndex = 3;
            lblQuantity.Text = "Số lượng tồn:";
            // 
            // lblCategory
            // 
            lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(96, 128);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(91, 66);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Loại thiết bị:";
            // 
            // txtDeviceId
            // 
            txtDeviceId.Dock = DockStyle.Fill;
            txtDeviceId.Location = new Point(193, 3);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.ReadOnly = true;
            txtDeviceId.Size = new Size(184, 27);
            txtDeviceId.TabIndex = 6;
            // 
            // numQuantity
            // 
            numQuantity.Dock = DockStyle.Fill;
            numQuantity.Location = new Point(573, 67);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(186, 27);
            numQuantity.TabIndex = 9;
            // 
            // cboCategory
            // 
            cboCategory.Dock = DockStyle.Fill;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(193, 131);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(184, 28);
            cboCategory.TabIndex = 10;
            // 
            // pnlNutBam
            // 
            pnlNutBam.ColumnCount = 1;
            pnlNutBam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlNutBam.Controls.Add(btnClear, 0, 3);
            pnlNutBam.Controls.Add(btnDelete, 0, 2);
            pnlNutBam.Controls.Add(btnUpdate, 0, 1);
            pnlNutBam.Controls.Add(btnAdd, 0, 0);
            pnlNutBam.Dock = DockStyle.Fill;
            pnlNutBam.Location = new Point(771, 3);
            pnlNutBam.Name = "pnlNutBam";
            pnlNutBam.RowCount = 4;
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            pnlNutBam.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            pnlNutBam.Size = new Size(297, 194);
            pnlNutBam.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.Location = new Point(15, 147);
            btnClear.Margin = new Padding(15, 3, 15, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(267, 44);
            btnClear.TabIndex = 3;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Location = new Point(15, 99);
            btnDelete.Margin = new Padding(15, 3, 15, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(267, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Location = new Point(15, 51);
            btnUpdate.Margin = new Padding(15, 3, 15, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(267, 42);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Location = new Point(15, 3);
            btnAdd.Margin = new Padding(15, 3, 15, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(267, 42);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(dgvDevices);
            pnlBottom.Dock = DockStyle.Fill;
            pnlBottom.Location = new Point(3, 209);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1071, 518);
            pnlBottom.TabIndex = 1;
            // 
            // dgvDevices
            // 
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevices.Dock = DockStyle.Fill;
            dgvDevices.Location = new Point(0, 0);
            dgvDevices.Name = "dgvDevices";
            dgvDevices.RowHeadersWidth = 51;
            dgvDevices.Size = new Size(1071, 518);
            dgvDevices.TabIndex = 0;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 730);
            Controls.Add(pnlMain);
            Name = "Form1";
            Text = "Form1";
            pnlMain.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            pnlNutBam.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlMain;
        private TableLayoutPanel pnlTop;
        private TableLayoutPanel pnlThongTin;
        private TableLayoutPanel pnlNutBam;
        private Panel pnlBottom;
        private TextBox txtDeviceName;
        private TextBox txtPrice;
        private Label lblId;
        private Label lblName;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblCategory;
        private TextBox txtDeviceId;
        private NumericUpDown numQuantity;
        private ComboBox cboCategory;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dgvDevices;
        private ErrorProvider errorProvider1;
    }
}
