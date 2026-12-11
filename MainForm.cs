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
        // Tăng kích thước phông chữ toàn bộ phần mềm để dễ đọc
        private readonly Font MainFont = new Font("Times New Roman", 13F, FontStyle.Regular);
        private readonly Font BoldFont = new Font("Times New Roman", 13F, FontStyle.Bold);
        private readonly Font HeaderFont = new Font("Times New Roman", 12F, FontStyle.Bold);
        private readonly Font NoteFont = new Font("Times New Roman", 11F, FontStyle.Italic);

        private Button btnMaHang = null!;
        private ComboBox cboMaHang = null!;
        private Label lblDbStatus = null!;

        // Controls nhập thông số (cột bên trái)
        private TextBox txtTenThongSo = null!;
        private NumericUpDown numTsBanDau = null!;
        private NumericUpDown numTsTrenRap = null!;
        private NumericUpDown numDoThucTe = null!;
        private NumericUpDown numDoCo = null!;
        private NumericUpDown numDoTieuHao = null!;

        // Nhóm nút thao tác (cột bên phải - xếp dọc)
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
            Size = new Size(1460, 800);
            MinimumSize = new Size(1340, 720);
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

        private NumericUpDown CreateSpecNumeric(decimal minVal, decimal defaultVal = 0m)
        {
            var num = new NumericUpDown
            {
                Font = MainFont,
                MinimumSize = new Size(140, 32),
                Height = 32,
                DecimalPlaces = 4,
                Increment = 0.1m,
                Minimum = minVal,
                Maximum = 999999m,
                Value = defaultVal,
                // Căn trái trong ô nhập để số không bị trượt/nhảy khuất khi gõ nhiều chữ số
                TextAlign = HorizontalAlignment.Left,
                Margin = new Padding(4, 6, 18, 6)
            };

            // Bôi đen toàn bộ giá trị khi Focus hoặc Click vào để nhập đè mượt mà, không nhảy con trỏ
            num.Enter += (s, e) => BeginInvoke(new Action(() => num.Select(0, num.Text.Length)));
            num.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && num.SelectionLength == 0)
                {
                    num.Select(0, num.Text.Length);
                }
            };
            return num;
        }

        private void InitializeUI()
        {
            // =================================================================
            // 1. KHUNG PHÍA TRÊN: NÚT MÃ HÀNG & CHỌN MÃ HÀNG
            // =================================================================
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(14, 12, 14, 8),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            btnMaHang = new Button
            {
                Text = "Mã hàng",
                Font = BoldFont,
                Width = 145,
                Height = 38,
                Location = new Point(14, 13),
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
                Location = new Point(178, 20)
            };

            cboMaHang = new ComboBox
            {
                Font = MainFont,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 440,
                Location = new Point(310, 16)
            };
            cboMaHang.SelectedIndexChanged += (s, e) => OnMaHangSelected();

            lblDbStatus = new Label
            {
                Text = $"CSDL: {Path.GetFileName(DatabaseHelper.DbPath)}",
                Font = NoteFont,
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(1250, 22)
            };

            pnlTop.Controls.Add(btnMaHang);
            pnlTop.Controls.Add(lblChonMh);
            pnlTop.Controls.Add(cboMaHang);
            pnlTop.Controls.Add(lblDbStatus);

            // =================================================================
            // 2. KHUNG THÔNG SỐ KỸ THUẬT: BÊN TRÁI LÀ Ô NHẬP, BÊN PHẢI LÀ CỘT NÚT DỌC
            // =================================================================
            GroupBox grpThongSo = new GroupBox
            {
                Text = "Thông số kỹ thuật",
                Font = BoldFont,
                Dock = DockStyle.Top,
                Height = 225,
                Padding = new Padding(14, 12, 14, 12)
            };

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 162F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // --- CỘT BÊN TRÁI: CÁC Ô NHẬP LIỆU + GHI CHÚ ---
            Panel pnlLeftInputs = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 4, 12, 4)
            };

            TableLayoutPanel tlpFields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 6,
                RowCount = 2
            };
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Label MakeFieldLabel(string text) => new Label
            {
                Text = text,
                Font = MainFont,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(2, 10, 8, 6)
            };

            // Hàng 1: Tên thông số -> TS ban đầu (cm) -> TS trên Rập (cm)
            Label lblTen = MakeFieldLabel("Tên thông số:");
            txtTenThongSo = new TextBox
            {
                Font = MainFont,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(160, 32),
                Margin = new Padding(4, 6, 18, 6)
            };

            Label lblBanDau = MakeFieldLabel("TS ban đầu (cm):");
            numTsBanDau = CreateSpecNumeric(0m, 0m);
            numTsBanDau.Dock = DockStyle.Fill;

            Label lblTrenRap = MakeFieldLabel("TS trên Rập (cm):");
            numTsTrenRap = CreateSpecNumeric(0m, 0m);
            numTsTrenRap.Dock = DockStyle.Fill;

            // Hàng 2: Đo thực tế (cm) -> Độ Co (%) -> Độ tiêu hao (cm)
            Label lblThucTe = MakeFieldLabel("Đo thực tế (cm):");
            numDoThucTe = CreateSpecNumeric(0m, 0m);
            numDoThucTe.Dock = DockStyle.Fill;

            Label lblDoCo = MakeFieldLabel("Độ Co (%):");
            numDoCo = CreateSpecNumeric(-100m, 0m);
            numDoCo.Maximum = 100m;
            numDoCo.Dock = DockStyle.Fill;

            Label lblTieuHao = MakeFieldLabel("Độ tiêu hao (cm):");
            numDoTieuHao = CreateSpecNumeric(-999m, 0.2m);
            numDoTieuHao.Dock = DockStyle.Fill;

            tlpFields.Controls.Add(lblTen, 0, 0);
            tlpFields.Controls.Add(txtTenThongSo, 1, 0);
            tlpFields.Controls.Add(lblBanDau, 2, 0);
            tlpFields.Controls.Add(numTsBanDau, 3, 0);
            tlpFields.Controls.Add(lblTrenRap, 4, 0);
            tlpFields.Controls.Add(numTsTrenRap, 5, 0);

            tlpFields.Controls.Add(lblThucTe, 0, 1);
            tlpFields.Controls.Add(numDoThucTe, 1, 1);
            tlpFields.Controls.Add(lblDoCo, 2, 1);
            tlpFields.Controls.Add(numDoCo, 3, 1);
            tlpFields.Controls.Add(lblTieuHao, 4, 1);
            tlpFields.Controls.Add(numDoTieuHao, 5, 1);

            Label lblNoteDoCo = new Label
            {
                Text = "* Ghi chú Độ Co (%): Số dương (+) là vải co, số âm (-) là vải dãn. Độ tiêu hao mặc định là 0.2 cm. (Nhấn Enter để chuyển ô tiếp theo)",
                Font = NoteFont,
                ForeColor = Color.FromArgb(153, 27, 27),
                AutoSize = true,
                Location = new Point(6, 122)
            };

            pnlLeftInputs.Controls.Add(lblNoteDoCo);
            pnlLeftInputs.Controls.Add(tlpFields);

            // --- CỘT BÊN PHẢI: NHÓM NÚT THÊM, SỬA, XÓA, NHẬP MỚI XẾP DỌC ---
            Panel pnlRightButtons = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 2, 2, 2)
            };

            Button CreateActionBtn(string text, int top, Color? backColor = null, bool enabled = true)
            {
                var btn = new Button
                {
                    Text = text,
                    Font = BoldFont,
                    Width = 136,
                    Height = 36,
                    Location = new Point(12, top),
                    Enabled = enabled,
                    Cursor = Cursors.Hand
                };
                if (backColor.HasValue)
                {
                    btn.BackColor = backColor.Value;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                }
                return btn;
            }

            btnThem = CreateActionBtn("Thêm", 2, Color.FromArgb(22, 101, 52), true);
            btnThem.Click += (s, e) => AddThongSo();

            btnSua = CreateActionBtn("Sửa", 44, null, false);
            btnSua.Click += (s, e) => UpdateThongSo();

            btnXoa = CreateActionBtn("Xóa", 86, null, false);
            btnXoa.Click += (s, e) => DeleteThongSo();

            btnLamMoi = CreateActionBtn("Nhập mới", 128, null, true);
            btnLamMoi.Font = MainFont;
            btnLamMoi.Click += (s, e) => ResetThongSoForm();

            pnlRightButtons.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            tlpMain.Controls.Add(pnlLeftInputs, 0, 0);
            tlpMain.Controls.Add(pnlRightButtons, 1, 0);

            grpThongSo.Controls.Add(tlpMain);

            // =================================================================
            // ĐIỀU HƯỚNG PHÍM ENTER: CHUYỂN LẦN LƯỢT QUA TỪNG Ô NHẬP
            // =================================================================
            Control[] orderedInputs =
            {
                txtTenThongSo,
                numTsBanDau,
                numTsTrenRap,
                numDoThucTe,
                numDoCo,
                numDoTieuHao
            };

            for (int i = 0; i < orderedInputs.Length; i++)
            {
                int currentIndex = i;
                orderedInputs[i].KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.SuppressKeyPress = true;
                        e.Handled = true;
                        if (currentIndex < orderedInputs.Length - 1)
                        {
                            orderedInputs[currentIndex + 1].Focus();
                        }
                        else
                        {
                            // Tại ô cuối cùng (Độ tiêu hao), nhấn Enter sẽ thực hiện lưu
                            if (_selectedThongSoId == null) AddThongSo();
                            else UpdateThongSo();
                        }
                    }
                };
            }

            // =================================================================
            // 3. Ô DANH SÁCH BÊN DƯỚI: DATAGRIDVIEW HIỂN THỊ THÔNG SỐ
            // =================================================================
            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 10, 14, 14)
            };

            dgvThongSo = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = MainFont,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(203, 213, 225),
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

            // Thiết lập màu sắc tương phản rõ nét giữa Tiêu đề cột, Hàng thường và Hàng được chọn
            dgvThongSo.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            dgvThongSo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvThongSo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThongSo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 58, 95);
            dgvThongSo.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvThongSo.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvThongSo.ColumnHeadersHeight = 50;

            dgvThongSo.DefaultCellStyle.BackColor = Color.White;
            dgvThongSo.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvThongSo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvThongSo.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvThongSo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvThongSo.RowTemplate.Height = 36;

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
            var colTen = new DataGridViewTextBoxColumn { Name = "TenThongSo", HeaderText = "Tên thông số", FillWeight = 135, MinimumWidth = 150 };
            var colBanDau = new DataGridViewTextBoxColumn { Name = "TsBanDau", HeaderText = "TS ban đầu\n(cm)", FillWeight = 85, MinimumWidth = 95 };
            var colTrenRap = new DataGridViewTextBoxColumn { Name = "TsTrenRap", HeaderText = "TS đo trên Rập\n(cm)", FillWeight = 95, MinimumWidth = 105 };
            var colLech1 = new DataGridViewTextBoxColumn { Name = "LechRapBanDau", HeaderText = "Độ lệch Rập/Ban đầu\n(cm)", FillWeight = 115, MinimumWidth = 125 };
            var colThucTe = new DataGridViewTextBoxColumn { Name = "DoThucTe", HeaderText = "TS đo thực tế\n(cm)", FillWeight = 95, MinimumWidth = 105 };
            var colLech2 = new DataGridViewTextBoxColumn { Name = "LechRapThucTe", HeaderText = "Độ lệch Rập/Thực tế\n(cm)", FillWeight = 115, MinimumWidth = 125 };
            var colDoCo = new DataGridViewTextBoxColumn { Name = "DoCo", HeaderText = "Độ co\n(%)", FillWeight = 75, MinimumWidth = 85 };
            var colTieuHao = new DataGridViewTextBoxColumn { Name = "DoTieuHao", HeaderText = "Độ tiêu hao\n(cm)", FillWeight = 85, MinimumWidth = 95 };
            var colTarget = new DataGridViewTextBoxColumn { Name = "Target", HeaderText = "Target\n(cm)", FillWeight = 90, MinimumWidth = 100 };
            var colDieuChinh = new DataGridViewTextBoxColumn { Name = "CanDieuChinh", HeaderText = "Cần điều chỉnh\n(cm)", FillWeight = 100, MinimumWidth = 110 };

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

        private static string FormatNum(double val)
        {
            double rounded = Math.Round(val, 4);
            if (rounded == 0) rounded = 0;
            return rounded.ToString("0.####", CultureInfo.InvariantCulture);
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

            item.TenThongSo = txtTenThongSo.Text.Trim();
            item.TsBanDau = (double)numTsBanDau.Value;
            item.TsTrenRap = (double)numTsTrenRap.Value;
            item.DoThucTe = (double)numDoThucTe.Value;
            item.DoCo = (double)numDoCo.Value;
            item.DoTieuHao = (double)numDoTieuHao.Value;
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

        private static decimal ParseDecimalSafe(object? cellValue, decimal fallback = 0m)
        {
            if (cellValue == null) return fallback;
            string s = cellValue.ToString()!.Replace("%", "").Trim();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                return val;
            }
            return fallback;
        }

        private void DgvThongSo_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvThongSo.Rows[e.RowIndex];

            _selectedThongSoId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTenThongSo.Text = row.Cells["TenThongSo"].Value?.ToString() ?? "";
            numTsBanDau.Value = Math.Clamp(ParseDecimalSafe(row.Cells["TsBanDau"].Value), numTsBanDau.Minimum, numTsBanDau.Maximum);
            numTsTrenRap.Value = Math.Clamp(ParseDecimalSafe(row.Cells["TsTrenRap"].Value), numTsTrenRap.Minimum, numTsTrenRap.Maximum);
            numDoThucTe.Value = Math.Clamp(ParseDecimalSafe(row.Cells["DoThucTe"].Value), numDoThucTe.Minimum, numDoThucTe.Maximum);
            numDoCo.Value = Math.Clamp(ParseDecimalSafe(row.Cells["DoCo"].Value), numDoCo.Minimum, numDoCo.Maximum);
            numDoTieuHao.Value = Math.Clamp(ParseDecimalSafe(row.Cells["DoTieuHao"].Value, 0.2m), numDoTieuHao.Minimum, numDoTieuHao.Maximum);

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
            numTsBanDau.Value = 0m;
            numTsTrenRap.Value = 0m;
            numDoThucTe.Value = 0m;
            numDoCo.Value = 0m;
            numDoTieuHao.Value = 0.2m;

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
            Size = new Size(880, 560);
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
                Height = 148,
                Padding = new Padding(12)
            };

            Label lblCode = new Label { Text = "Mã hàng:", Font = _mainFont, AutoSize = true, Location = new Point(18, 38) };
            txtCode = new TextBox { Font = _mainFont, Width = 230, Location = new Point(108, 34) };

            Label lblNgay = new Label { Text = "Ngày thêm:", Font = _mainFont, AutoSize = true, Location = new Point(360, 38) };
            dtpNgayThem = new DateTimePicker
            {
                Font = _mainFont,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Value = DateTime.Now,
                Width = 155,
                Location = new Point(465, 34)
            };

            chkSuDung = new CheckBox
            {
                Text = "Sử dụng",
                Font = _boldFont,
                Checked = true,
                AutoSize = true,
                Location = new Point(645, 36)
            };

            btnThem = new Button
            {
                Text = "Thêm",
                Font = _boldFont,
                Width = 96,
                Height = 34,
                Location = new Point(18, 90),
                BackColor = Color.FromArgb(22, 101, 52),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Click += (s, e) => AddItem();

            btnSua = new Button { Text = "Sửa", Font = _boldFont, Width = 96, Height = 34, Location = new Point(122, 90), Enabled = false, Cursor = Cursors.Hand };
            btnSua.Click += (s, e) => UpdateItem();

            btnXoa = new Button { Text = "Xóa", Font = _boldFont, Width = 96, Height = 34, Location = new Point(226, 90), Enabled = false, Cursor = Cursors.Hand };
            btnXoa.Click += (s, e) => DeleteItem();

            btnMoi = new Button { Text = "Nhập mới", Font = _mainFont, Width = 104, Height = 34, Location = new Point(330, 90), Cursor = Cursors.Hand };
            btnMoi.Click += (s, e) => ResetForm();

            Label lblSearch = new Label { Text = "Tìm kiếm:", Font = _mainFont, AutoSize = true, Location = new Point(470, 96) };
            txtTimKiem = new TextBox { Font = _mainFont, Width = 280, Location = new Point(560, 92) };
            txtTimKiem.TextChanged += (s, e) => LoadData();

            // Enter trong ô Mã hàng sẽ lưu nhanh
            txtCode.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    if (_selectedId == null) AddItem();
                    else UpdateItem();
                }
            };

            grpInput.Controls.AddRange(new Control[]
            {
                lblCode, txtCode, lblNgay, dtpNgayThem, chkSuDung,
                btnThem, btnSua, btnXoa, btnMoi, lblSearch, txtTimKiem
            });

            Panel pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };

            dgvMaHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = _mainFont,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(203, 213, 225),
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };

            // Thiết lập màu sắc tương phản cao cho bảng Mã hàng (tiêu đề xanh đậm chữ trắng, hàng xen kẽ rõ nét)
            dgvMaHang.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            dgvMaHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            dgvMaHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMaHang.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 58, 95);
            dgvMaHang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvMaHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMaHang.ColumnHeadersHeight = 40;

            dgvMaHang.DefaultCellStyle.BackColor = Color.White;
            dgvMaHang.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvMaHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvMaHang.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvMaHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvMaHang.RowTemplate.Height = 34;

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
                int rowIdx = dgvMaHang.Rows.Add(
                    item.Id,
                    item.Code,
                    item.CreatedDate,
                    item.IsActive ? "Sử dụng" : "Không sử dụng"
                );

                // Tô màu chữ trạng thái để phân biệt nhanh
                dgvMaHang.Rows[rowIdx].Cells["IsActive"].Style.ForeColor = item.IsActive
                    ? Color.FromArgb(22, 101, 52)
                    : Color.FromArgb(153, 27, 27);
                dgvMaHang.Rows[rowIdx].Cells["IsActive"].Style.Font = _boldFont;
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
