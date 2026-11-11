using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Bai1
{
    public partial class Form1 : Form
    {
        BindingList<Device> deviceList;
        BindingSource bindingSource;

        public Form1()
        {
            InitializeComponent();

            deviceList = new BindingList<Device>();
            bindingSource = new BindingSource();

            // Khoi tao giao dien
            SetupForm();

            // Gan du lieu
            bindingSource.DataSource = deviceList;
            dgvDevices.DataSource = bindingSource;

            // Gan su kien
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;
        }

        // 1. Cau hinh Form va DataGridView
        private void SetupForm()
        {
            txtDeviceId.ReadOnly = true;

            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCategory.Items.Add("Điện thoại");
            cboCategory.Items.Add("Laptop");
            cboCategory.Items.Add("Máy tính bảng");
            cboCategory.Items.Add("Phụ kiện");
            cboCategory.Items.Add("Thiết bị gia dụng");

            numQuantity.Minimum = 0;
            numQuantity.Maximum = 100000;

            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Tao cot Ma thiet bi
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DeviceId",
                HeaderText = "Mã thiết bị",
                Name = "colDeviceId",
                FillWeight = 15
            });

            // Tao cot Ten thiet bi
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DeviceName",
                HeaderText = "Tên thiết bị",
                Name = "colDeviceName",
                FillWeight = 25
            });

            // Tao cot Loai thiet bi
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Loại thiết bị",
                Name = "colCategory",
                FillWeight = 20
            });

            // Tao cot Don gia
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Đơn giá",
                Name = "colPrice",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            // Tao cot So luong
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng tồn",
                Name = "colQuantity",
                FillWeight = 15
            });

            errorProvider1.ContainerControl = this;
            errorProvider1.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;
        }

        // 2. Tao ma thiet bi tu dong
        private string GenerateDeviceId()
        {
            return "TB" + (deviceList.Count + 1)
                .ToString("D3");
        }

        // 3. Kiem tra du lieu
        private bool ValidateInput()
        {
            bool valid = true;

            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(
                    txtDeviceName, "Tên thiết bị không được để trống!");
                valid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cboCategory, "Vui lòng chọn loại thiết bị!");
                valid = false;
            }

            decimal price;

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price) || price < 0)
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá phải là số hợp lệ và không được âm!");
                valid = false;
            }

            return valid;
        }

        // 4. Them moi thiet bi
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            decimal price = decimal.Parse(
                txtPrice.Text.Trim(),
                CultureInfo.CurrentCulture);

            Device device = new Device(
                GenerateDeviceId(),
                txtDeviceName.Text.Trim(),
                cboCategory.Text,
                price,
                (int)numQuantity.Value
            );

            deviceList.Add(device);

            MessageBox.Show(
                "Thêm thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }

        // 5. Chon dong tren DataGridView
        private void dgvDevices_SelectionChanged(
            object sender, EventArgs e)
        {
            if (bindingSource.Current == null)
                return;

            Device device = bindingSource.Current as Device;

            if (device == null)
                return;

            txtDeviceId.Text = device.DeviceId;
            txtDeviceName.Text = device.DeviceName;
            cboCategory.SelectedItem = device.Category;
            txtPrice.Text = device.Price.ToString(
                CultureInfo.CurrentCulture);
            numQuantity.Value = Math.Min(
                numQuantity.Maximum,
                Math.Max(numQuantity.Minimum, device.Quantity));

            errorProvider1.Clear();
        }

        // 6. Cap nhat thiet bi
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật!");
                return;
            }

            if (!ValidateInput())
                return;

            Device device = bindingSource.Current as Device;

            if (device == null)
                return;

            decimal price = decimal.Parse(
                txtPrice.Text.Trim(),
                CultureInfo.CurrentCulture);

            device.DeviceName = txtDeviceName.Text.Trim();
            device.Category = cboCategory.Text;
            device.Price = price;
            device.Quantity = (int)numQuantity.Value;

            bindingSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // 7. Xoa thiet bi
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();

                MessageBox.Show("Xóa thiết bị thành công!");

                ClearForm();
            }
        }

        // 8. Lam moi Form
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtDeviceId.Clear();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;

            errorProvider1.Clear();

            dgvDevices.ClearSelection();
            bindingSource.Position = -1;
            txtDeviceName.Focus();
        }
    }
}
