using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Bai2
{
    public partial class Form1 : Form
    {
        private BindingList<Product> productList;
        private BindingSource bindingSource;

        private string selectedImagePath = "";
        private int nextId = 1;

        private readonly CultureInfo vi =
            CultureInfo.GetCultureInfo("vi-VN");

        public Form1()
        {
            InitializeComponent();

            productList = new BindingList<Product>();
            bindingSource = new BindingSource();

            SetupForm();

            bindingSource.DataSource = productList;
            dgvProducts.DataSource = bindingSource;

            // Su kien nut chuc nang
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnChooseImage.Click += btnChooseImage_Click;

            // Su kien DataGridView
            dgvProducts.SelectionChanged +=
                dgvProducts_SelectionChanged;

            // Su kien MenuStrip
            mnuOpenFile.Click += mnuOpenFile_Click;
            mnuSaveReport.Click += mnuSaveReport_Click;
            mnuImportCSV.Click += mnuImportCSV_Click;
            mnuExportCSV.Click += mnuExportCSV_Click;
            mnuExit.Click += mnuExit_Click;

            // Su kien Timer
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

            // Cap nhat thong tin
            productList.ListChanged +=
                productList_ListChanged;

            UpdateStatus();
            LoadSampleData();
            ClearForm();
        }

        // 1. CAU HINH FORM
        private void SetupForm()
        {
            this.Text = "QUAN LY KHO HANG";
            this.StartPosition = FormStartPosition.CenterScreen;

            txtProductId.ReadOnly = true;

            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCategory.Items.Clear();

            cboCategory.Items.Add("Điện thoại");
            cboCategory.Items.Add("Laptop");
            cboCategory.Items.Add("Máy tính bảng");
            cboCategory.Items.Add("Phụ kiện");
            cboCategory.Items.Add("Thiết bị gia dụng");

            numQuantity.Minimum = 0;
            numQuantity.Maximum = 100000;

            picProductImage.SizeMode =
                PictureBoxSizeMode.Zoom;

            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.RowHeadersVisible = false;

            // Cot ma san pham
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colProductId",
                    HeaderText = "Mã sản phẩm",
                    DataPropertyName = "ProductId",
                    FillWeight = 15
                });

            // Cot ten san pham
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colProductName",
                    HeaderText = "Tên sản phẩm",
                    DataPropertyName = "ProductName",
                    FillWeight = 25
                });

            // Cot loai san pham
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colCategory",
                    HeaderText = "Loại sản phẩm",
                    DataPropertyName = "Category",
                    FillWeight = 18
                });

            // Cot don gia
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colPrice",
                    HeaderText = "Đơn giá",
                    DataPropertyName = "Price",
                    FillWeight = 18,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N0",
                        Alignment =
                        DataGridViewContentAlignment.MiddleRight
                    }
                });

            // Cot so luong
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colQuantity",
                    HeaderText = "Số lượng",
                    DataPropertyName = "Quantity",
                    FillWeight = 12
                });

            // Cot ten file anh
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colImage",
                    HeaderText = "Hình ảnh",
                    DataPropertyName = "ImageFileName",
                    FillWeight = 18
                });

            lblTotalQuantity.Text = "Tổng số lượng: 0";
            lblTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
            lblTime.Text = "Thời gian: ";
        }
        
        // 2. DU LIEU MAU
        
        private void LoadSampleData()
        {
            productList.Add(new Product
            {
                ProductId = "SP001",
                ProductName = "iPhone 15",
                Category = "Điện thoại",
                Price = 25000000,
                Quantity = 10
            });

            productList.Add(new Product
            {
                ProductId = "SP002",
                ProductName = "MacBook Air M2",
                Category = "Laptop",
                Price = 28000000,
                Quantity = 5
            });

            productList.Add(new Product
            {
                ProductId = "SP003",
                ProductName = "Samsung Galaxy S24",
                Category = "Điện thoại",
                Price = 22000000,
                Quantity = 8
            });

            productList.Add(new Product
            {
                ProductId = "SP004",
                ProductName = "iPad Gen 10",
                Category = "Máy tính bảng",
                Price = 12000000,
                Quantity = 12
            });

            productList.Add(new Product
            {
                ProductId = "SP005",
                ProductName = "Tai nghe AirPods Pro",
                Category = "Phụ kiện",
                Price = 6000000,
                Quantity = 20
            });

            nextId = 6;
        }

        private string GenerateProductId()
        {
            string id;

            do
            {
                id = "SP" + nextId.ToString("D3");
                nextId++;
            }
            while (productList.Any(
                p => p.ProductId == id));

            return id;
        }
        
        // 3. KIEM TRA DU LIEU
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(
                txtProductName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên sản phẩm!");

                txtProductName.Focus();
                return false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn loại sản phẩm!");

                cboCategory.Focus();
                return false;
            }

            decimal price;

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                vi,
                out price) || price < 0)
            {
                MessageBox.Show(
                    "Đơn giá không hợp lệ!");

                txtPrice.Focus();
                return false;
            }

            return true;
        }

        private decimal GetPrice()
        {
            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                vi,
                out decimal price);

            return price;
        }
        
        // 4. THEM SAN PHAM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            Product product = new Product
            {
                ProductId = GenerateProductId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.Text,
                Price = GetPrice(),
                Quantity = (int)numQuantity.Value,
                ImagePath = selectedImagePath
            };

            productList.Add(product);

            MessageBox.Show(
                "Thêm sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }
        
        // 5. CHON SAN PHAM TREN GRID
        private void dgvProducts_SelectionChanged(
            object sender, EventArgs e)
        {
            Product product =
                bindingSource.Current as Product;

            if (product == null)
                return;

            txtProductId.Text = product.ProductId;
            txtProductName.Text = product.ProductName;

            cboCategory.SelectedItem = product.Category;

            txtPrice.Text =
                product.Price.ToString("N0", vi);

            numQuantity.Value = Math.Min(
                numQuantity.Maximum,
                Math.Max(numQuantity.Minimum,
                product.Quantity));

            selectedImagePath = product.ImagePath;

            DisplayImage(selectedImagePath);
        }
        
        // 6. CAP NHAT SAN PHAM
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Product product =
                bindingSource.Current as Product;

            if (product == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần cập nhật!");

                return;
            }

            if (!ValidateInput())
                return;

            product.ProductName =
                txtProductName.Text.Trim();

            product.Category = cboCategory.Text;
            product.Price = GetPrice();
            product.Quantity = (int)numQuantity.Value;
            product.ImagePath = selectedImagePath;

            bindingSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật sản phẩm thành công!");
        }

        // 7. XOA SAN PHAM
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần xóa!");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();

                MessageBox.Show(
                    "Xóa sản phẩm thành công!");

                ClearForm();
            }
        }

        // 8. LAM MOI FORM
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;

            selectedImagePath = "";

            DisplayImage("");

            dgvProducts.ClearSelection();

            bindingSource.Position = -1;

            txtProductName.Focus();
        }

        // 9. CHON ANH SAN PHAM
        private void btnChooseImage_Click(
            object sender, EventArgs e)
        {
            using (OpenFileDialog dialog =
                new OpenFileDialog())
            {
                dialog.Title = "Chọn ảnh sản phẩm";

                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    selectedImagePath = dialog.FileName;

                    DisplayImage(selectedImagePath);
                }
            }
        }

        private void DisplayImage(string path)
        {
            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;
                picProductImage.Image = null;
                oldImage.Dispose();
            }

            if (string.IsNullOrWhiteSpace(path) ||
                !File.Exists(path))
            {
                return;
            }

            try
            {
                using (Image original = Image.FromFile(path))
                {
                    picProductImage.Image =
                        new Bitmap(original);
                }
            }
            catch
            {
                MessageBox.Show(
                    "Không thể hiển thị ảnh!");
            }
        }
        
        // 10. XUAT FILE CSV
        private void ExportCSV()
        {
            using (SaveFileDialog dialog =
                new SaveFileDialog())
            {
                dialog.Title = "Xuất báo cáo kho hàng";

                dialog.Filter =
                    "CSV Files (*.csv)|*.csv";

                dialog.FileName = "BaoCaoKhoHang.csv";

                if (dialog.ShowDialog() !=
                    DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            dialog.FileName,
                            false,
                            new UTF8Encoding(true)))
                    {
                        writer.WriteLine(
                            "ProductId,ProductName,Category,Price,Quantity,ImagePath");

                        foreach (Product p in productList)
                        {
                            string line =
                                CsvEscape(p.ProductId) + "," +
                                CsvEscape(p.ProductName) + "," +
                                CsvEscape(p.Category) + "," +
                                p.Price.ToString(
                                    CultureInfo.InvariantCulture) + "," +
                                p.Quantity + "," +
                                CsvEscape(p.ImagePath ?? "");

                            writer.WriteLine(line);
                        }
                    }

                    MessageBox.Show(
                        "Xuất báo cáo thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi xuất file: " + ex.Message);
                }
            }
        }

        private string CsvEscape(string value)
        {
            if (value == null)
                value = "";

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }
        
        // 11. NHAP FILE CSV
        private void ImportCSV()
        {
            using (OpenFileDialog dialog =
                new OpenFileDialog())
            {
                dialog.Title = "Chọn file CSV";

                dialog.Filter =
                    "CSV Files (*.csv)|*.csv";

                if (dialog.ShowDialog() !=
                    DialogResult.OK)
                    return;

                try
                {
                    List<Product> imported =
                        new List<Product>();

                    using (StreamReader reader =
                        new StreamReader(
                            dialog.FileName,
                            Encoding.UTF8,
                            true))
                    {
                        string line;

                        // Bo qua dong tieu de
                        reader.ReadLine();

                        int lineNumber = 1;

                        while ((line = reader.ReadLine()) != null)
                        {
                            lineNumber++;

                            if (string.IsNullOrWhiteSpace(line))
                                continue;

                            List<string> fields =
                                ParseCSVLine(line);

                            if (fields.Count != 6)
                            {
                                throw new Exception(
                                    "Dữ liệu không hợp lệ tại dòng " +
                                    lineNumber);
                            }

                            decimal price;
                            int quantity;

                            if (!decimal.TryParse(
                                fields[3],
                                NumberStyles.Number,
                                CultureInfo.InvariantCulture,
                                out price) || price < 0)
                            {
                                throw new Exception(
                                    "Đơn giá không hợp lệ tại dòng " +
                                    lineNumber);
                            }

                            if (!int.TryParse(
                                fields[4],
                                out quantity) || quantity < 0)
                            {
                                throw new Exception(
                                    "Số lượng không hợp lệ tại dòng " +
                                    lineNumber);
                            }

                            Product p = new Product
                            {
                                ProductId = fields[0],
                                ProductName = fields[1],
                                Category = fields[2],
                                Price = price,
                                Quantity = quantity,
                                ImagePath = fields[5]
                            };

                            imported.Add(p);
                        }
                    }

                    // Kiem tra ma trung
                    HashSet<string> ids =
                        new HashSet<string>(
                            StringComparer.OrdinalIgnoreCase);

                    foreach (Product p in imported)
                    {
                        if (string.IsNullOrWhiteSpace(p.ProductId) ||
                            !ids.Add(p.ProductId))
                        {
                            throw new Exception(
                                "Mã sản phẩm bị trống hoặc trùng nhau.");
                        }
                    }

                    // Nap lai danh sach
                    productList.Clear();

                    foreach (Product p in imported)
                    {
                        productList.Add(p);
                    }

                    nextId = productList.Count + 1;

                    // Tim so tiep theo
                    foreach (Product p in productList)
                    {
                        string id = p.ProductId;

                        if (id.StartsWith("SP") &&
                            int.TryParse(id.Substring(2),
                                out int number))
                        {
                            nextId = Math.Max(
                                nextId, number + 1);
                        }
                    }

                    ClearForm();

                    MessageBox.Show(
                        "Nhập dữ liệu thành công!\nSố sản phẩm: " +
                        productList.Count,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi nhập CSV: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Doc mot dong CSV, ho tro dau phay trong chuoi co ngoac kep
        private List<string> ParseCSVLine(string line)
        {
            List<string> fields = new List<string>();

            StringBuilder field = new StringBuilder();

            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }

            if (inQuotes)
                throw new FormatException(
                    "Dòng CSV có dấu ngoặc kép không hợp lệ.");

            fields.Add(field.ToString());

            return fields;
        }

        
        // 12. CAP NHAT STATUS STRIP
        private void productList_ListChanged(
            object sender, ListChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int totalQuantity = 0;
            decimal totalValue = 0;

            foreach (Product p in productList)
            {
                totalQuantity += p.Quantity;

                totalValue +=
                    p.Price * p.Quantity;
            }

            lblTotalQuantity.Text =
                "Tổng số lượng: " +
                totalQuantity.ToString("N0", vi);

            lblTotalValue.Text =
                "Tổng giá trị kho: " +
                totalValue.ToString("N0", vi) +
                " VNĐ";
        }

        // 13. DONG HO THOI GIAN
        private void timer1_Tick(
            object sender, EventArgs e)
        {
            lblTime.Text =
                "Thời gian: " +
                DateTime.Now.ToString("HH:mm:ss");
        }
        
        // 14. MENUSTRIP
        private void mnuOpenFile_Click(
            object sender, EventArgs e)
        {
            ImportCSV();
        }

        private void mnuSaveReport_Click(
            object sender, EventArgs e)
        {
            ExportCSV();
        }

        private void mnuImportCSV_Click(
            object sender, EventArgs e)
        {
            ImportCSV();
        }

        private void mnuExportCSV_Click(
            object sender, EventArgs e)
        {
            ExportCSV();
        }

        private void mnuExit_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }
        
        // 15. XAC NHAN THOAT
        private void Form1_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
