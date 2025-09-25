using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QlyThongtinSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // tránh lỗi khi click tiêu đề
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

                // Gán giá trị vào các control nhập liệu
                txtStudentID.Text = row.Cells[0].Value.ToString();
                txtFullName.Text = row.Cells[1].Value.ToString();

                if (row.Cells[2].Value.ToString() == "Nam")
                    optMale.Checked = true;
                else
                    optFemale.Checked = true;

                txtAverageScore.Text = row.Cells[3].Value.ToString();
                cmbFaculty.SelectedItem = row.Cells[4].Value.ToString();
            }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFaculty.Items.Add("QTKD");
            cmbFaculty.Items.Add("CNTT");
            cmbFaculty.Items.Add("NNA");

            // Sau khi đã Add Item thì mới set SelectedIndex
            cmbFaculty.SelectedIndex = 0; // Mặc định QTKD
            optFemale.Checked = true;

            // Cấu hình DataGridView
            dgvStudent.ColumnCount = 5;
            dgvStudent.Columns[0].Name = "MSSV";
            dgvStudent.Columns[1].Name = "Họ Tên";
            dgvStudent.Columns[2].Name = "Giới Tính";
            dgvStudent.Columns[3].Name = "ĐTB";
            dgvStudent.Columns[4].Name = "Khoa";
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            txtTotalMale.Text = "0";
            txtTotalFemale.Text = "0";


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string mssv = txtStudentID.Text.Trim();
                string name = txtFullName.Text.Trim();
                string gender = optMale.Checked ? "Nam" : "Nữ";
                string dtb = txtAverageScore.Text.Trim();
                string faculty = cmbFaculty.SelectedItem.ToString();

                // Kiểm tra MSSV đã tồn tại chưa
                bool found = false;
                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == mssv)
                    {
                        // Cập nhật
                        row.Cells[1].Value = name;
                        row.Cells[2].Value = gender;
                        row.Cells[3].Value = dtb;
                        row.Cells[4].Value = faculty;

                        MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    // Thêm mới
                    dgvStudent.Rows.Add(mssv, name, gender, dtb, faculty);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
                }

                UpdateCounter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string mssv = txtStudentID.Text.Trim();
                bool found = false;

                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == mssv)
                    {
                        found = true;
                        DialogResult dr = MessageBox.Show(
                            "Bạn có chắc chắn muốn xóa?", "Xác nhận",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (dr == DialogResult.Yes)
                        {
                            dgvStudent.Rows.Remove(row);
                            MessageBox.Show("Xóa sinh viên thành công!", "Thông báo");
                            UpdateCounter();
                        }
                        break;
                    }
                }

                if (!found)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void UpdateCounter()
        {
            int male = 0, female = 0;
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") male++;
                    else female++;
                }
            }

            txtTotalMale.Text = male.ToString();
            txtTotalFemale.Text = female.ToString();
        }
    }
}
