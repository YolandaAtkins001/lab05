using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using lab05_BUS;
using lab05_DAL.data2;

namespace lab05.GUI
{
    public partial class QuanLySinhVien : Form
    {
        private readonly BindingList<Student> _students = new BindingList<Student>();
        private BindingSource _view;
        private string _selectedImagePath;
        private FaculltyService _facultyService = new FaculltyService();
        private StudentService _studentService = new StudentService();

        public QuanLySinhVien()
        {
            InitializeComponent();
            // Không còn tạo menuChucNang, mọi chức năng đã chuyển sang MenuStrip
        }

        private void FormQuanLySinhVien_Load(object sender, EventArgs e)
        {
            // Nạp dữ liệu Khoa từ DB
            var dsKhoa = _facultyService.GetAll();
            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = "FacultyName";
            cboKhoa.ValueMember = "FacultyID";

            // Nạp tất cả sinh viên từ DB
            ReloadStudents();

            _view = new BindingSource();
            _view.DataSource = _students;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.DataSource = _view;

            ApplyFilter();
        }

        private void ReloadStudents()
        {
            var students = _studentService.GetAll();
            _students.Clear();
            foreach (var s in students)
            {
                _students.Add(s);
            }
        }

        private string EnsureImagesDirectory()
        {
            var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!Directory.Exists(imagesDir))
            {
                Directory.CreateDirectory(imagesDir);
            }
            return imagesDir;
        }

        private string SaveAvatarToImages(string sourcePath, string studentId)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                return null;

            var imagesDir = EnsureImagesDirectory();
            var ext = Path.GetExtension(sourcePath);
            var safeStudentId = string.IsNullOrWhiteSpace(studentId) ? null : string.Join("", studentId.Split(Path.GetInvalidFileNameChars()));
            var fileName = !string.IsNullOrWhiteSpace(safeStudentId)
                ? $"{safeStudentId}{ext}"
                : $"avatar_{DateTime.Now:yyyyMMdd_HHmmssfff}{ext}";
            var destPath = Path.Combine(imagesDir, fileName);

            try
            {
                File.Copy(sourcePath, destPath, true);
                return destPath;
            }
            catch
            {
                return null;
            }
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            var mssv = txtMSSV.Text.Trim();
            var hoTen = txtHoTen.Text.Trim();
            var selectedFaculty = cboKhoa.SelectedItem as Faculty;
            var khoa = selectedFaculty != null ? selectedFaculty.FacultyName : null;
            var dtbText = txtDiemTB.Text.Trim();

            if (string.IsNullOrEmpty(mssv))
            {
                MessageBox.Show("Vui lòng nhập MSSV.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return;
            }
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ Tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (string.IsNullOrEmpty(khoa))
            {
                MessageBox.Show("Vui lòng chọn Khoa.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return;
            }
            if (!double.TryParse(dtbText, out var dtb) || dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số trong khoảng 0 - 10.", "Giá trị không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return;
            }

            try
            {
                // Nếu đã chọn ảnh từ nơi khác, copy vào thư mục Images của ứng dụng (thực hiện khi bấm Lưu)
                string avatarPathToSave = _selectedImagePath;
                if (!string.IsNullOrWhiteSpace(_selectedImagePath) && !IsPathUnderImages(_selectedImagePath))
                {
                    var copied = SaveAvatarToImages(_selectedImagePath, mssv);
                    if (!string.IsNullOrWhiteSpace(copied))
                        avatarPathToSave = copied;
                }

                var toSave = new Student
                {
                    StudentID = mssv,
                    FullName = hoTen,
                    AverageScore = dtb,
                    FacultyID = selectedFaculty?.FacultyID,
                    Avatar = avatarPathToSave
                };
                _studentService.AddOrUpdate(toSave);

                // Reload from DB to reflect latest state
                ReloadStudents();
                ApplyFilter();
                ClearInputs(keepMSSV: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsPathUnderImages(string path)
        {
            try
            {
                var imagesDir = EnsureImagesDirectory();
                var fullPath = Path.GetFullPath(path);
                var fullImages = Path.GetFullPath(imagesDir) + Path.DirectorySeparatorChar;
                return fullPath.StartsWith(fullImages, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0 && string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Chọn một dòng hoặc nhập MSSV để xóa.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                string studentId = null;
                if (dgvSinhVien.SelectedRows.Count > 0)
                {
                    var row = dgvSinhVien.SelectedRows[0];
                    if (row.DataBoundItem is Student selected)
                    {
                        studentId = selected.StudentID;
                    }
                }
                else
                {
                    studentId = txtMSSV.Text.Trim();
                }

                if (!string.IsNullOrWhiteSpace(studentId))
                {
                    _studentService.DeleteById(studentId);
                }

                ReloadStudents();
                ApplyFilter();
                ClearInputs(keepMSSV: false);
                LoadAvatar(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
                return;

            var row = dgvSinhVien.SelectedRows[0];
            if (row?.DataBoundItem is Student s)
            {
                txtMSSV.Text = s.StudentID;
                txtHoTen.Text = s.FullName;
                cboKhoa.SelectedItem = (cboKhoa.DataSource as IEnumerable<Faculty>)?.FirstOrDefault(f => f.FacultyName == s.Faculty?.FacultyName);
                txtDiemTB.Text = s.AverageScore.ToString("0.##");
                _selectedImagePath = s.Avatar;
                LoadAvatar(s.Avatar);
            }
        }

        private void chkChuyenNganh_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            // Nút này CHỈ chọn file ảnh và hiển thị, KHÔNG lưu DB.
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tất cả (*.*)|*.*";
                ofd.Multiselect = false;
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    _selectedImagePath = ofd.FileName;
                    LoadAvatar(_selectedImagePath);
                }
            }
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {
            // Giữ hành vi: click ảnh để CHỌN file, không lưu DB
            btnUploadImage_Click(sender, e);
        }

        private void ApplyFilter()
        {
            if (_view == null) return;

            if (chkChuyenNganh.Checked)
            {
                var filtered = new BindingList<Student>(_students.Where(s =>
                    s.Major == null).ToList());
                _view.DataSource = filtered;
            }
            else
            {
                _view.DataSource = _students;
            }

            dgvSinhVien.DataSource = _view;
        }

        private void LoadAvatar(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    picAvatar.Image = null;
                    return;
                }

                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (var ms = new MemoryStream())
                    {
                        fs.CopyTo(ms);
                        ms.Position = 0;
                        picAvatar.Image = Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                picAvatar.Image = null;
            }
        }

        private void ClearInputs(bool keepMSSV)
        {
            if (!keepMSSV) txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            _selectedImagePath = null;
            LoadAvatar(null);
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;
        }

        private void lblThongTinSinhVien_Click(object sender, EventArgs e)
        {

        }

        private void grpThongTin_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void BtnRegisterMajor_Click(object sender, EventArgs e)
        {
            var frm = new frmRegister();
            frm.ShowDialog();
            ReloadStudents();
            ApplyFilter();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}