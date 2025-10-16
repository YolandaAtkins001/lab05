using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using lab05_BUS;
using lab05_DAL.data2;

namespace lab05.GUI
{
    public partial class frmRegister : Form
    {
        private readonly FaculltyService facultyService = new FaculltyService();
        private readonly MayjorService majorService = new MayjorService();
        private readonly StudentService studentService = new StudentService();

        // Cache students and track current selection
        private readonly Dictionary<string, Student> _studentMap = new Dictionary<string, Student>(StringComparer.OrdinalIgnoreCase);
        private string _currentStudentId;
        private bool _isInternalChange;

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                var faculties = facultyService.GetAll();
                cboKhoa.DataSource = faculties;
                cboKhoa.DisplayMember = "FacultyName";
                cboKhoa.ValueMember = "FacultyID";
                cboKhoa.SelectedIndex = faculties.Count > 0 ? 0 : -1;

                // Load majors for initial faculty
                if (cboKhoa.SelectedItem is Faculty selectedFaculty)
                {
                    var majors = majorService.GetByFacultyId(selectedFaculty.FacultyID);
                    cboChuyenNganh.DataSource = majors;
                    cboChuyenNganh.DisplayMember = "Name";
                    cboChuyenNganh.ValueMember = "MajorID";
                }

                // Show ALL students in grid
                var allStudents = studentService.GetAll();
                BindGrid(allStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update majors list based on selected Khoa
            if (cboKhoa.SelectedItem is Faculty selectedFaculty)
            {
                _isInternalChange = true;
                var majors = majorService.GetByFacultyId(selectedFaculty.FacultyID);
                cboChuyenNganh.DataSource = majors;
                cboChuyenNganh.DisplayMember = "Name";
                cboChuyenNganh.ValueMember = "MajorID";
                _isInternalChange = false;
            }

            // If a student is selected and this change is user-driven, persist Faculty change and clear Major
            if (_isInternalChange) return;
            if (string.IsNullOrEmpty(_currentStudentId)) return;
            if (!(cboKhoa.SelectedItem is Faculty fac)) return;

            if (_studentMap.TryGetValue(_currentStudentId, out var st))
            {
                st.FacultyID = fac.FacultyID;
                st.MajorID = null; // reset major when faculty changes
                try
                {
                    studentService.AddOrUpdate(new Student
                    {
                        StudentID = st.StudentID,
                        FullName = st.FullName,
                        AverageScore = st.AverageScore,
                        FacultyID = st.FacultyID,
                        MajorID = st.MajorID,
                        Avatar = st.Avatar
                    });
                    UpdateCurrentRowCells(fac.FacultyName, string.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật khoa: " + ex.Message);
                }
            }
        }

        private void cboChuyenNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInternalChange) return;
            if (string.IsNullOrEmpty(_currentStudentId)) return;
            if (!(cboChuyenNganh.SelectedItem is Major major)) return;

            if (_studentMap.TryGetValue(_currentStudentId, out var st))
            {
                if (cboKhoa.SelectedItem is Faculty fac)
                {
                    st.FacultyID = fac.FacultyID; // ensure faculty consistent
                }
                st.MajorID = major.MajorID;
                try
                {
                    studentService.AddOrUpdate(new Student
                    {
                        StudentID = st.StudentID,
                        FullName = st.FullName,
                        AverageScore = st.AverageScore,
                        FacultyID = st.FacultyID,
                        MajorID = st.MajorID,
                        Avatar = st.Avatar
                    });
                    UpdateCurrentRowCells(null, major.Name);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật chuyên ngành: " + ex.Message);
                }
            }
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                _currentStudentId = null;
                return;
            }
            var row = dgvSinhVien.SelectedRows[0];
            var mssvObj = row.Cells["colMSSV"].Value;
            _currentStudentId = mssvObj != null ? mssvObj.ToString() : null;
            if (string.IsNullOrEmpty(_currentStudentId)) return;
            if (!_studentMap.TryGetValue(_currentStudentId, out var st)) return;

            _isInternalChange = true;
            // Set Khoa combo according to student
            if (st.FacultyID.HasValue)
            {
                var faculties = cboKhoa.DataSource as List<Faculty>;
                if (faculties != null)
                {
                    var idx = faculties.FindIndex(f => f.FacultyID == st.FacultyID.Value);
                    cboKhoa.SelectedIndex = idx >= 0 ? idx : cboKhoa.SelectedIndex;
                }
            }
            // Load majors for that faculty and set selection
            if (st.FacultyID.HasValue)
            {
                var majors = majorService.GetByFacultyId(st.FacultyID.Value);
                cboChuyenNganh.DataSource = majors;
                cboChuyenNganh.DisplayMember = "Name";
                cboChuyenNganh.ValueMember = "MajorID";
                if (st.MajorID.HasValue)
                {
                    var selIdx = majors.FindIndex(m => m.MajorID == st.MajorID.Value);
                    cboChuyenNganh.SelectedIndex = selIdx >= 0 ? selIdx : -1;
                }
                else
                {
                    cboChuyenNganh.SelectedIndex = -1;
                }
            }
            else
            {
                cboChuyenNganh.DataSource = null;
            }
            _isInternalChange = false;
        }

        private void UpdateCurrentRowCells(string facultyName, string majorName)
        {
            if (dgvSinhVien.SelectedRows.Count == 0) return;
            var row = dgvSinhVien.SelectedRows[0];
            if (facultyName != null)
                row.Cells["colKhoa"].Value = facultyName;
            if (majorName != null)
                row.Cells["colChuyenNganh"].Value = majorName;
        }

        private void BindGrid(List<lab05_DAL.data2.Student> students)
        {
            _studentMap.Clear();
            dgvSinhVien.Rows.Clear();
            foreach (var s in students)
            {
                _studentMap[s.StudentID] = s;
                int idx = dgvSinhVien.Rows.Add();
                dgvSinhVien.Rows[idx].Cells["colChon"].Value = false;
                dgvSinhVien.Rows[idx].Cells["colMSSV"].Value = s.StudentID;
                dgvSinhVien.Rows[idx].Cells["colHoTen"].Value = s.FullName;
                dgvSinhVien.Rows[idx].Cells["colKhoa"].Value = s.Faculty?.FacultyName;
                dgvSinhVien.Rows[idx].Cells["colChuyenNganh"].Value = s.Major != null ? s.Major.Name : string.Empty;
                dgvSinhVien.Rows[idx].Cells["colDTB"].Value = s.AverageScore;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cboChuyenNganh.SelectedItem is lab05_DAL.data2.Major selectedMajor)
            {
                var selectedStudents = new List<string>();
                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    var selected = row.Cells["colChon"].Value;
                    if (selected != null && selected is bool && (bool)selected)
                    {
                        var mssv = row.Cells["colMSSV"].Value?.ToString();
                        if (!string.IsNullOrEmpty(mssv))
                            selectedStudents.Add(mssv);
                    }
                }
                if (selectedStudents.Count == 0)
                {
                    MessageBox.Show("Chọn sinh viên để đăng ký chuyên ngành.");
                    return;
                }
                int facultyId = (cboKhoa.SelectedItem as lab05_DAL.data2.Faculty)?.FacultyID ?? selectedMajor.FacultyID;
                studentService.RegisterMajor(selectedStudents, facultyId, selectedMajor.MajorID);
                MessageBox.Show("Đăng ký chuyên ngành thành công!");

                var allStudents = studentService.GetAll();
                BindGrid(allStudents);
            }
            else
            {
                MessageBox.Show("Hãy chọn chuyên ngành.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvSinhVien_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.IsCurrentCellDirty)
            {
                dgvSinhVien.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void lblChuyenNganh_Click(object sender, EventArgs e)
        {

        }
    }
}