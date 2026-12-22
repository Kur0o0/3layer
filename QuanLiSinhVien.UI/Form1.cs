using System.Globalization;
using QuanLiSinhVien.BLL;
using QuanLiSinhVien.DAL.Model;

namespace QuanLiSinhVien.UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _studentService = new StudentService();

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            btnTaiLai.Click += btnTaiLai_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLocDat.Click += btnLocDat_Click;
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            lblTrangThai.Text = "Dang ket noi co so du lieu...";
            lblTrangThai.ForeColor = Color.DarkBlue;

            try
            {
                await _studentService.KhoiTaoDatabaseAsync();
                await TaiDanhSachLop();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private void HienThiLoi(Exception ex)
        {
            lblTrangThai.Text = "Loi: " + ex.GetBaseException().Message;
            lblTrangThai.ForeColor = Color.Red;

            MessageBox.Show(
                ex.ToString(),
                "Loi thao tac co so du lieu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private bool LayDiem(out double diem)
        {
            if (!double.TryParse(
                txtDiem.Text.Trim(),
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out diem))
            {
                MessageBox.Show("Diem khong hop le!");
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        private bool LayMaLop(out int maLop)
        {
            maLop = 0;

            if (cboLop.SelectedIndex < 0 ||
                cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui long chon lop!");
                cboLop.Focus();
                return false;
            }

            try
            {
                maLop = Convert.ToInt32(cboLop.SelectedValue);
                return true;
            }
            catch
            {
                MessageBox.Show("Khong lay duoc ma lop. Vui long chon lai lop!");
                return false;
            }
        }

        private void CauHinhLuoiSinhVien()
        {
            if (dgvSinhVien.Columns["Class"] is { } colClass)
            {
                colClass.Visible = false;
            }

            if (dgvSinhVien.Columns["ClassId"] is { } colClassId)
            {
                colClassId.Visible = false;
            }

            if (dgvSinhVien.Columns["ClassName"] is { } colClassName)
            {
                colClassName.HeaderText = "Lop";
            }
        }

        private async Task TaiDanhSachLop()
        {
            try
            {
                var danhSachLop = await _studentService.LayDanhSachLopAsync();

                cboLop.DataSource = null;
                cboLop.DisplayMember = "ClassName";
                cboLop.ValueMember = "Id";
                cboLop.DataSource = danhSachLop;

                cboLop.SelectedIndex = -1;

                lblTrangThai.Text =
                    $"Da tai {danhSachLop.Count} lop hoc.";
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private async Task TaiDanhSach()
        {
            try
            {
                var danhSach = await _studentService.LayDanhSachAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.AutoGenerateColumns = true;
                dgvSinhVien.DataSource = danhSach;

                CauHinhLuoiSinhVien();

                lblTrangThai.Text =
                    $"Da tai {danhSach.Count} sinh vien.";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private async void btnTaiLai_Click(object? sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();
        }

        private void dgvSinhVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString(
                    CultureInfo.CurrentCulture);

                if (sv.ClassId.HasValue && cboLop.DataSource != null)
                {
                    cboLop.SelectedValue = sv.ClassId.Value;
                }
                else
                {
                    cboLop.SelectedIndex = -1;
                }
            }
        }

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui long nhap ho ten!");
                txtHoTen.Focus();
                return;
            }
            if (!LayDiem(out double diem))
                return;
            if (!LayMaLop(out int maLop))
                return;

            btnThem.Enabled = false;
            try
            {
                var svMoi = new Student
                {
                    FullName = hoTen,
                    Grade = diem,
                    ClassId = maLop
                };

                await _studentService.ThemAsync(svMoi);
                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();
                cboLop.SelectedIndex = -1;

                lblTrangThai.Text =
                    $"Them sinh vien thanh cong! Ma SV: {svMoi.Id}";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
            finally
            {
                btnThem.Enabled = true;
            }
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui long chon sinh vien can sua!");
                return;
            }

            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui long nhap ho ten!");
                return;
            }

            if (!LayDiem(out double diemMoi))
                return;

            if (!LayMaLop(out int maLop))
                return;

            try
            {
                var svCapNhat = new Student
                {
                    Id = svDangChon.Id,
                    FullName = hoTen,
                    Grade = diemMoi,
                    ClassId = maLop
                };

                bool thanhCong = await _studentService.SuaAsync(svCapNhat);

                if (!thanhCong)
                {
                    MessageBox.Show("Khong tim thay sinh vien!");
                    await TaiDanhSach();
                    return;
                }

                await TaiDanhSach();

                lblTrangThai.Text = "Cap nhat sinh vien thanh cong!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui long chon sinh vien can xoa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Ban co chac muon xoa \"{svDangChon.FullName}\"?",
                "Xac nhan xoa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                await _studentService.XoaAsync(svDangChon.Id);
                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();
                cboLop.SelectedIndex = -1;

                lblTrangThai.Text = "Xoa sinh vien thanh cong!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private async void btnLocDat_Click(object? sender, EventArgs e)
        {
            try
            {
                var ketQua = await _studentService.LayDanhSachDatAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.AutoGenerateColumns = true;
                dgvSinhVien.DataSource = ketQua;

                CauHinhLuoiSinhVien();

                lblTrangThai.Text =
                    $"Tim thay {ketQua.Count} sinh vien dat (>= 5).";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }
    }
}
