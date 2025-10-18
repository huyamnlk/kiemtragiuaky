using DAL.MODEL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace De02
{
    public partial class frmSanpham : Form
    {
        SanphamBLL bll = new SanphamBLL();

        public frmSanpham()
        {
            InitializeComponent();
        }

        private void frmSanpham_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
            LoadSanpham();
            SetButtonState(true); // Ban đầu khóa nút lưu / không lưu
        }

        private void LoadLoaiSP()
        {
            cmbLoai.DataSource = bll.GetLoaiSP();
            cmbLoai.DisplayMember = "TenLoai";
            cmbLoai.ValueMember = "MaLoai";
        }

        private void LoadSanpham()
        {
            dgvSanPham.AutoGenerateColumns = false;

            dgvSanPham.Columns["MaSP"].DataPropertyName = "MaSP";
            dgvSanPham.Columns["TenSP"].DataPropertyName = "TenSP";
            dgvSanPham.Columns["Ngaynhap"].DataPropertyName = "Ngaynhap";
            dgvSanPham.Columns["LoaiSP"].DataPropertyName = "TenLoai";

            dgvSanPham.DataSource = bll.GetAll()
                .Select(x => new
                {
                    x.MaSP,
                    x.TenSP,
                    x.Ngaynhap,
                    TenLoai = x.LoaiSP.TenLoai
                }).ToList();
        }

        private void bntThem_Click(object sender, EventArgs e)
        {
            ResetForm();
            SetButtonState(false); // Cho phép lưu / không lưu
        }

        private void bntSua_Click(object sender, EventArgs e)
        {
            SetButtonState(false); // Cho phép lưu / không lưu
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bll.Delete(txtMaSP.Text);
                LoadSanpham();
                ResetForm();
            }
        }

        private void bntLuu_Click(object sender, EventArgs e)
        {
            var sp = new Sanpham()
            {
                MaSP = txtMaSP.Text,
                TenSP = txtTenSP.Text,
                Ngaynhap = dtpNgayNhap.Value,
                MaLoai = cmbLoai.SelectedValue.ToString()
            };

            if (bll.GetAll().Any(x => x.MaSP == sp.MaSP))
                bll.Update(sp);
            else
                bll.Add(sp);

            LoadSanpham();
            SetButtonState(true);
        }

        private void bntKLuu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn hủy lưu?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ResetForm();
                SetButtonState(true);
            }
            ResetForm();
            SetButtonState(true);
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();

                if (row.Cells["Ngaynhap"].Value != null)
                    dtpNgayNhap.Value = Convert.ToDateTime(row.Cells["Ngaynhap"].Value);

                cmbLoai.Text = row.Cells["LoaiSP"].Value?.ToString();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvSanPham.AutoGenerateColumns = false;

            dgvSanPham.DataSource = bll.SearchByName(txtTim.Text)
                .Select(x => new
                {
                    x.MaSP,
                    x.TenSP,
                    x.Ngaynhap,
                    TenLoai = x.LoaiSP.TenLoai
                }).ToList();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        
        private void SetButtonState(bool isNormal)
        {
            bntThem.Enabled = isNormal;
            bntSua.Enabled = isNormal;
            bntXoa.Enabled = isNormal;
            bntThoat.Enabled = isNormal;
            bntTim.Enabled = isNormal;

            bntLuu.Enabled = !isNormal;
            bntKLuu.Enabled = !isNormal;
        }

        private void ResetForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtTim.Clear();
            dtpNgayNhap.Value = DateTime.Now;
            if (cmbLoai.Items.Count > 0)
                cmbLoai.SelectedIndex = 0;
        }
    }
}
