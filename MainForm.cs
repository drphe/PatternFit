using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace PatternFit
{
    public class MainForm : Form
    {
        private readonly Font MainFont = new Font("Times New Roman", 11F, FontStyle.Regular);
        private readonly Font BoldFont = new Font("Times New Roman", 11F, FontStyle.Bold);
        private readonly Font HeaderFont = new Font("Times New Roman", 10.5F, FontStyle.Bold);

        private Button btnMaHang = null!;
        private ComboBox cboMaHang = null!;
        private Label lblDbStatus = null!;

        private TextBox txtTenThongSo = null!;
        private TextBox txtTsBanDau = null!;
        private TextBox txtTsTrenRap = null!;
        private TextBox txtDoThucTe = null!;
        private TextBox txtDoCo = null!;
        private TextBox txtDoTieuHao = null!;

        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;

        private DataGridView dgvThongSo = null!;

        private List<MaHangItem> _activeMaHangs = new();
        private int? _selectedThongSoId = null;

        public MainForm()
        {
            Text = "PatternFit - Quản lý Thông số May đo";
            Size = new Size(1260, 700);
            MinimumSize = new Size(1100, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = MainFont;
            BackColor = Color.White;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            InitializeUI();
            DatabaseHelper.InitializeDatabase();
            LoadActiveMaHangCombo();
        }

        private void InitializeUI()
        {
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(12, 10, 12, 6),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            btnMaHang = new Button
            {
                Text = "Mã hàng",
                Font = BoldFont,
                Width = 130,
                Height = 34,
                Location = new Point(12, 11),
                BackColor = Color.FromArgb(30, 58, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMaHang.FlatAppearance.BorderSize = 0;
            btnMaHang.Click += (s, e) => OpenMaHangPopup();

            Label lblChonMh = new Label
            {
                Text = "Chọn Mã hàng:",
                Font = BoldFont,
                AutoSize = true,
                Location = new Point(162, 18)
            };

            cboMaHang = new ComboBox
            {
                Font = MainFont,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 360,
                Location = new Point(275, 14)
            };
            cboMaHang.SelectedIndexChanged += (s, e) => OnMaHangSelected();

            lblDbStatus = new Label
            {
                Text = $"CSDL: {Path.GetFileName(DatabaseHelper.DbPath)}",
                Font = new Font("Times New Roman", 9.5F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(1080, 19)
            };

            pnlTop.Controls.Add(btnMaHang);
            pnlTop.Controls.Add(lblChonMh);
            pnlTop.Controls.Add(cboMaHang);
            pnlTop.Controls.Add(lblDbStatus);

            GroupBox grpThongSo = new GroupBox
            {
                Text = "Thông số kỹ thuật",
                Font = BoldFont,
                Dock = DockStyle.Top,
                Height = 158,
                Padding = new Padding(12)
            };

            Label lblTen = new Label { Text = "Tên thông số:", Font = MainFont, AutoSize = true, Location = new Point(18, 34) };
            txtTenThongSo = new TextBox { Font = MainFont, Width = 220, Location = new Point(125, 30) };

            Label lblBanDau = new Label { Text = "TS ban đầu:", Font = MainFont, AutoSize = true, Location = new Point(375, 34) };
            txtTsBanDau = new TextBox { Font = MainFont, Width = 150, Location = new Point(470, 30) };

            Label lblTrenRap = new Label { Text = "TS trên Rập:", Font = MainFont, AutoSize = true, Location = new Point(655, 34) };
            txtTsTrenRap = new TextBox { Font = MainFont, Width = 150, Location = new Point(755, 30) };

            Label lblThucTe = new Label { Text = "Đo thực tế:", Font = MainFont, AutoSize = true, Location = new Point(18, 74) };
            txtDoThucTe = new TextBox { Font = MainFont, Width = 220, Location = new Point(125, 70) };

            Label lblDoCo = new Label { Text = "Độ Co (%):", Font = MainFont, AutoSize = true, Location = new Point(375, 74) };
            txtDoCo = new TextBox { Font = MainFont, Width = 150, Location = new Point(470, 70) };

            Label lblTieuHao = new Label { Text = "Độ tiêu hao:", Font = MainFont, AutoSize = true, Location = new Point(655, 74) };
            txtDoTieuHao = new TextBox { Font = MainFont, Width = 150, Location = new Point(755, 70) };

            btnThem = new Button
            {
                Text = "Thêm",
                Font = BoldFont,
                Width = 105,
                Height = 32,
                Location = new Point(18, 112),
                BackColor = Color.FromArgb(22, 101, 52),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Click += (s, e) => AddThongSo();

            btnSua = new Button
            {
                Text = "Sửa",
                Font = BoldFont,
                Width = 105,
                Height = 32,
                Location = new Point(135, 112),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnSua.Click += (s, e) => UpdateThongSo();

            btnXoa = new Button
            {
                Text = "Xóa",
                Font = BoldFont,
                Width = 105,
                Height = 32,
                Location = new Point(252, 112),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnXoa.Click += (s, e) => DeleteThongSo();

            btnLamMoi = new Button
            {
                Text = "Nhập mới",
                Font = MainFont,
                Width = 105,
                Height = 32,
                Location = new Point(369, 112),
                Cursor = Cursors.Hand
            };
            btnLamMoi.Click += (s, e) => ResetThongSoForm();

            foreach (var tb in new[] { txtTenThongSo, txtTsBanDau, txtTsTrenRap, txtDoThucTe, txtDoCo, txtDoTieuHao })
            {
                tb.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.SuppressKeyPress = true;
                        if (_selectedThongSoId == null) AddThongSo();
                        else UpdateThongSo();
                    }
                };
            }

            grpThongSo.Controls.AddRange(new Control[]
            {
                lblTen, txtTenThongSo, lblBanDau, txtTsBanDau, lblTrenRap, txtTsTrenRap,
                lblThucTe, txtDoThucTe, lblDoCo, txtDoCo, lblTieuHao, txtDoTieuHao,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 8, 12, 12)
            };

            dgvThongSo = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = MainFont,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };

            dgvThongSo.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            dgvThongSo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 236, 245);
            dgvThongSo.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvThongSo.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvThongSo.ColumnHeadersHeight = 38;
            dgvThongSo.RowTemplate.Height = 30;
            dgvThongSo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            SetupGridColumns();
            dgvThongSo.CellClick += DgvThongSo_CellClick;

            pnlGrid.Controls.Add(dgvThongSo);

            Controls.Add(pnlGrid);
            Controls.Add(grpThongSo);
            Controls.Add(pnlTop);
        }

        private void SetupGridColumns()
        {
            dgvThongSo.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false };
            var colTen = new DataGridViewTextBoxColumn { Name = "TenThongSo", HeaderText = "Tên thông số", FillWeight = 110 };
            var colBanDau = new DataGridViewTextBoxColumn { Name = "TsBanDau", HeaderText = "TS ban đầu", FillWeight = 85 };
            var colTrenRap = new DataGridViewTextBoxColumn { Name = "TsTrenRap", HeaderText = "TS đo trên Rập", FillWeight = 95 };
            var colLech1 = new DataGridViewTextBoxColumn { Name = "LechRapBanDau", HeaderText = "Độ lệch Rập/Ban đầu", FillWeight = 115 };
            var colThucTe = new DataGridViewTextBoxColumn { Name = "DoThucTe", HeaderText = "TS đo thực tế", FillWeight = 95 };
            var colLech2 = new DataGridViewTextBoxColumn { Name = "LechRapThucTe", HeaderText = "Độ lệch Rập/Thực tế", FillWeight = 115 };
            var colDoCo = new DataGridViewTextBoxColumn { Name = "DoCo", HeaderText = "Độ co", FillWeight = 75 };
            var colTieuHao = new DataGridViewTextBoxColumn { Name = "DoTieuHao", HeaderText = "Độ tiêu hao", FillWeight = 85 };
            var colTarget = new DataGridViewTextBoxColumn { Name = "Target", HeaderText = "Target", FillWeight = 90 };
            var colDieuChinh = new DataGridViewTextBoxColumn { Name = "CanDieuChinh", HeaderText = "Cần điều chỉnh", FillWeight = 100 };

            dgvThongSo.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colTen, colBanDau, colTrenRap, colLech1,
                colThucTe, colLech2, colDoCo, colTieuHao, colTarget, colDieuChinh
            });

            foreach (DataGridViewColumn col in dgvThongSo.Columns)
            {
                col.DefaultCellStyle.Alignment = col.Name == "TenThongSo"
                    ? DataGridViewContentAlignment.MiddleLeft
                    : DataGridViewContentAlignment.MiddleCenter;
            }

            colTarget.DefaultCellStyle.Font = BoldFont;
            colDieuChinh.DefaultCellStyle.Font = BoldFont;
            colDieuChinh.DefaultCellStyle.ForeColor = Color.DarkRed;
        }

        private void OpenMaHangPopup()
        {
            using var popup = new MaHangPopupForm(MainFont, BoldFont, HeaderFont);
            popup.ShowDialog(this);
            LoadActiveMaHangCombo();
        }

        private void LoadActiveMaHangCombo()
        {
            int? previousId = (cboMaHang.SelectedItem as MaHangItem)?.Id;
            _activeMaHangs = DatabaseHelper.GetMaHangList(onlyActive: true);

            cboMaHang.DataSource = null;
            cboMaHang.DisplayMember = "DisplayText";
            cboMaHang.ValueMember = "Id";
            cboMaHang.DataSource = _activeMaHangs;

            if (_activeMaHangs.Count > 0)
            {
                int idx = previousId.HasValue
                    ? _activeMaHangs.FindIndex(x => x.Id == previousId.Value)
                    : 0;
                cboMaHang.SelectedIndex = idx >= 0 ? idx : 0;
                OnMaHangSelected();
            }
            else
            {
                dgvThongSo.Rows.Clear();
                ResetThongSoForm();
            }
        }

        private void OnMaHangSelected()
        {
            ResetThongSoForm();
            LoadThongSoGrid();
        }

        private static bool TryParseDoubleFlexible(string input, out double result)
        {
            string cleaned = input.Trim().Replace(",", ".").Replace("%", "");
            if (string.IsNullOrEmpty(cleaned))
            {
                result = 0;
                return true;
            }
            return double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
        }

        private static string FormatNum(double val)
        {
            double rounded = Math.Round(val, 2);
            if (rounded == 0) rounded = 0;
            return rounded.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private void LoadThongSoGrid()
        {
            dgvThongSo.Rows.Clear();
            if (cboMaHang.SelectedItem is not MaHangItem selectedMh) return;

            var items = DatabaseHelper.GetThongSoByMaHang(selectedMh.Id);
            foreach (var item in items)
            {
                dgvThongSo.Rows.Add(
                    item.Id,
                    item.TenThongSo,
                    FormatNum(item.TsBanDau),
                    FormatNum(item.TsTrenRap),
                    FormatNum(item.LechRapBanDau),
                    FormatNum(item.DoThucTe),
                    FormatNum(item.LechRapThucTe),
                    $"{FormatNum(item.DoCo)}%",
                    FormatNum(item.DoTieuHao),
                    FormatNum(item.Target),
                    FormatNum(item.CanDieuChinh)
                );
            }
            dgvThongSo.ClearSelection();
        }

        private bool TryBuildThongSoFromInputs(int maHangId, out ThongSoItem item)
        {
            item = new ThongSoItem { MaHangId = maHangId };

            if (string.IsNullOrWhiteSpace(txtTenThongSo.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên thông số.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenThongSo.Focus();
                return false;
            }

            if (!TryParseDoubleFlexible(txtTsBanDau.Text, out double bd) ||
                !TryParseDoubleFlexible(txtTsTrenRap.Text, out double rap) ||
                !TryParseDoubleFlexible(txtDoThucTe.Text, out double tt) ||
                !TryParseDoubleFlexible(txtDoCo.Text, out double co) ||
                !TryParseDoubleFlexible(txtDoTieuHao.Text, out double th))
            {
                MessageBox.Show("Các giá trị thông số phải là số hợp lệ (VD: 58, 58.3 hoặc -1).", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            item.TenThongSo = txtTenThongSo.Text.Trim();
            item.TsBanDau = bd;
            item.TsTrenRap = rap;
            item.DoThucTe = tt;
            item.DoCo = co;
            item.DoTieuHao = th;
            return true;
        }

        private void AddThongSo()
        {
            if (cboMaHang.SelectedItem is not MaHangItem selectedMh)
            {
                MessageBox.Show("Vui lòng bấm nút 'Mã hàng' để tạo và chọn một mã hàng trước.", "Chưa có Mã hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryBuildThongSoFromInputs(selectedMh.Id, out var item)) return;

            DatabaseHelper.AddThongSo(item);
            ResetThongSoForm();
            LoadThongSoGrid();
        }

        private void DgvThongSo_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvThongSo.Rows[e.RowIndex];

            _selectedThongSoId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTenThongSo.Text = row.Cells["TenThongSo"].Value?.ToString() ?? "";
            txtTsBanDau.Text = row.Cells["TsBanDau"].Value?.ToString() ?? "";
            txtTsTrenRap.Text = row.Cells["TsTrenRap"].Value?.ToString() ?? "";
            txtDoThucTe.Text = row.Cells["DoThucTe"].Value?.ToString() ?? "";
            txtDoCo.Text = (row.Cells["DoCo"].Value?.ToString() ?? "").Replace("%", "");
            txtDoTieuHao.Text = row.Cells["DoTieuHao"].Value?.ToString() ?? "";

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThem.Enabled = false;
        }

        private void UpdateThongSo()
        {
            if (_selectedThongSoId == null || cboMaHang.SelectedItem is not MaHangItem selectedMh) return;
            if (!TryBuildThongSoFromInputs(selectedMh.Id, out var item)) return;

            item.Id = _selectedThongSoId.Value;
            DatabaseHelper.UpdateThongSo(item);
            ResetThongSoForm();
            LoadThongSoGrid();
        }

        private void DeleteThongSo()
        {
            if (_selectedThongSoId == null) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa thông số này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteThongSo(_selectedThongSoId.Value);
                ResetThongSoForm();
                LoadThongSoGrid();
            }
        }

        private void ResetThongSoForm()
        {
            _selectedThongSoId = null;
            txtTenThongSo.Clear();
            txtTsBanDau.Clear();
            txtTsTrenRap.Clear();
            txtDoThucTe.Clear();
            txtDoCo.Clear();
            txtDoTieuHao.Clear();

            dgvThongSo.ClearSelection();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtTenThongSo.Focus();
        }
    }

    public class MaHangPopupForm : Form
    {
        private readonly Font _mainFont;
        private readonly Font _boldFont;
        private readonly Font _headerFont;

        private TextBox txtCode = null!;
        private DateTimePicker dtpNgayThem = null!;
        private CheckBox chkSuDung = null!;
        private TextBox txtTimKiem = null!;

        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnMoi = null!;

        private DataGridView dgvMaHang = null!;
        private int? _selectedId = null;

        public MaHangPopupForm(Font mainFont, Font boldFont, Font headerFont)
        {
            _mainFont = mainFont;
            _boldFont = boldFont;
            _headerFont = headerFont;

            Text = "Quản lý Mã hàng";
            Size = new Size(780, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = _mainFont;
            BackColor = Color.White;

            InitializePopupUI();
            LoadData();
        }

        private void InitializePopupUI()
        {
            GroupBox grpInput = new GroupBox
            {
                Text = "Thông tin Mã hàng",
                Font = _boldFont,
                Dock = DockStyle.Top,
                Height = 128,
                Padding = new Padding(10)
            };

            Label lblCode = new Label { Text = "Mã hàng:", Font = _mainFont, AutoSize = true, Location = new Point(16, 34) };
            txtCode = new TextBox { Font = _mainFont, Width = 210, Location = new Point(92, 30) };

            Label lblNgay = new Label { Text = "Ngày thêm:", Font = _mainFont, AutoSize = true, Location = new Point(320, 34) };
            dtpNgayThem = new DateTimePicker
            {
                Font = _mainFont,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Value = DateTime.Now,
                Width = 135,
                Location = new Point(408, 30)
            };

            chkSuDung = new CheckBox
            {
                Text = "Sử dụng",
                Font = _boldFont,
                Checked = true,
                AutoSize = true,
                Location = new Point(570, 33)
            };

            btnThem = new Button { Text = "Thêm", Font = _boldFont, Width = 85, Height = 30, Location = new Point(16, 76) };
            btnThem.Click += (s, e) => AddItem();

            btnSua = new Button { Text = "Sửa", Font = _boldFont, Width = 85, Height = 30, Location = new Point(109, 76), Enabled = false };
            btnSua.Click += (s, e) => UpdateItem();

            btnXoa = new Button { Text = "Xóa", Font = _boldFont, Width = 85, Height = 30, Location = new Point(202, 76), Enabled = false };
            btnXoa.Click += (s, e) => DeleteItem();

            btnMoi = new Button { Text = "Nhập mới", Font = _mainFont, Width = 90, Height = 30, Location = new Point(295, 76) };
            btnMoi.Click += (s, e) => ResetForm();

            Label lblSearch = new Label { Text = "Tìm kiếm:", Font = _mainFont, AutoSize = true, Location = new Point(435, 82) };
            txtTimKiem = new TextBox { Font = _mainFont, Width = 230, Location = new Point(512, 78) };
            txtTimKiem.TextChanged += (s, e) => LoadData();

            grpInput.Controls.AddRange(new Control[]
            {
                lblCode, txtCode, lblNgay, dtpNgayThem, chkSuDung,
                btnThem, btnSua, btnXoa, btnMoi, lblSearch, txtTimKiem
            });

            Panel pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            dgvMaHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = _mainFont,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };

            dgvMaHang.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            dgvMaHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 236, 245);
            dgvMaHang.ColumnHeadersHeight = 34;
            dgvMaHang.RowTemplate.Height = 28;

            dgvMaHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dgvMaHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Mã hàng", FillWeight = 150 });
            dgvMaHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedDate", HeaderText = "Ngày thêm", FillWeight = 90 });
            dgvMaHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "IsActive", HeaderText = "Trạng thái", FillWeight = 90 });

            dgvMaHang.Columns["CreatedDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMaHang.Columns["IsActive"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMaHang.CellClick += DgvMaHang_CellClick;

            pnlGrid.Controls.Add(dgvMaHang);

            Controls.Add(pnlGrid);
            Controls.Add(grpInput);
        }

        private void LoadData()
        {
            dgvMaHang.Rows.Clear();
            var list = DatabaseHelper.GetMaHangList(keyword: txtTimKiem.Text, onlyActive: false);
            foreach (var item in list)
            {
                dgvMaHang.Rows.Add(
                    item.Id,
                    item.Code,
                    item.CreatedDate,
                    item.IsActive ? "Sử dụng" : "Không sử dụng"
                );
            }
            dgvMaHang.ClearSelection();
        }

        private void DgvMaHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvMaHang.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtCode.Text = row.Cells["Code"].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells["CreatedDate"].Value?.ToString(), out DateTime dt))
            {
                dtpNgayThem.Value = dt;
            }
            chkSuDung.Checked = (row.Cells["IsActive"].Value?.ToString() == "Sử dụng");

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThem.Enabled = false;
        }

        private void AddItem()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.AddMaHang(txtCode.Text, dtpNgayThem.Value.ToString("yyyy-MM-dd"), chkSuDung.Checked);
                ResetForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thêm mã hàng (có thể bị trùng mã):\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateItem()
        {
            if (_selectedId == null) return;
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.UpdateMaHang(_selectedId.Value, txtCode.Text, dtpNgayThem.Value.ToString("yyyy-MM-dd"), chkSuDung.Checked);
                ResetForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteItem()
        {
            if (_selectedId == null) return;
            if (MessageBox.Show("Xóa mã hàng này sẽ xóa toàn bộ thông số liên quan. Tiếp tục?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteMaHang(_selectedId.Value);
                ResetForm();
                LoadData();
            }
        }

        private void ResetForm()
        {
            _selectedId = null;
            txtCode.Clear();
            dtpNgayThem.Value = DateTime.Now;
            chkSuDung.Checked = true;
            dgvMaHang.ClearSelection();

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtCode.Focus();
        }
    }
}
