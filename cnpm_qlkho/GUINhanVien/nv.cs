using System;
using System.Data;
using System.Windows.Forms;
using cnpm_qlkho.BLL;

namespace cnpm_qlkho.GUI
{
    public partial class nv : Form
    {
        private BLL_MatHang bll = new BLL_MatHang();

        public nv()
        {
            InitializeComponent();
        }

        private void nv_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            LoadTreeView();
            LoadMatHang();
        }

        // ── Load DataGridView ──────────────────────────────────────
        private void LoadMatHang()
        {
            dgvMatHang.DataSource = bll.GetAllMatHang();

            // Auto fit dữ liệu
            dgvMatHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMatHang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvMatHang.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            DatTenCot();
        }

        private void DatTenCot()
        {
            if (dgvMatHang.Columns.Count == 0) return;

            dgvMatHang.Columns["maMH"].HeaderText = "Mã MH";
            dgvMatHang.Columns["maDM"].HeaderText = "Mã DM";
            dgvMatHang.Columns["tenDM"].HeaderText = "Tên danh mục";
            dgvMatHang.Columns["tenMH"].HeaderText = "Tên mặt hàng";
            dgvMatHang.Columns["donGia"].HeaderText = "Đơn giá";
            dgvMatHang.Columns["soLuongTon"].HeaderText = "Số lượng tồn";
        }

        // ── Load ComboBox danh mục ─────────────────────────────────
        private void LoadDanhMuc()
        {
            DataTable dt = bll.GetAllDanhMuc();

            cmbMaDM.DataSource = dt;
            cmbMaDM.DisplayMember = "tenDM";
            cmbMaDM.ValueMember = "maDM";
            cmbMaDM.SelectedIndex = -1;
        }

        // ── Load TreeView ──────────────────────────────────────────
        private void LoadTreeView()
        {
            treeView1.Nodes.Clear();

            DataTable dtDM = bll.GetAllDanhMuc();

            foreach (DataRow dm in dtDM.Rows)
            {
                string maDM = dm["maDM"].ToString().Trim();
                string tenDM = dm["tenDM"].ToString().Trim();

                TreeNode nodeCha = new TreeNode(tenDM);
                nodeCha.Tag = maDM;

                DataTable dtMH = bll.GetMatHangTheoDanhMuc(maDM);

                foreach (DataRow mh in dtMH.Rows)
                {
                    string tenMH = mh["tenMH"].ToString().Trim();
                    string maMH = mh["maMH"].ToString().Trim();

                    TreeNode nodeCon = new TreeNode(tenMH);
                    nodeCon.Tag = maMH;

                    nodeCha.Nodes.Add(nodeCon);
                }

                treeView1.Nodes.Add(nodeCha);
            }

            treeView1.ExpandAll();
        }

        // ── Click DataGridView ─────────────────────────────────────
        private void dgvMatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMatHang.Rows[e.RowIndex];

            txtMaMH.Text = row.Cells["maMH"].Value?.ToString().Trim();
            txtTenMH.Text = row.Cells["tenMH"].Value?.ToString().Trim();

            numDonGia.Value =
                row.Cells["donGia"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["donGia"].Value)
                : 0;

            numSoLuongTon.Value =
                row.Cells["soLuongTon"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["soLuongTon"].Value)
                : 0;

            cmbMaDM.SelectedValue =
                row.Cells["maDM"].Value?.ToString().Trim();
        }

        // ── Reset Form ─────────────────────────────────────────────
        private void XoaForm()
        {
            txtMaMH.Clear();
            txtTenMH.Clear();

            numDonGia.Value = 0;
            numSoLuongTon.Value = 0;

            cmbMaDM.SelectedIndex = -1;
        }

        // ── Thêm ───────────────────────────────────────────────────
        private void btnthem_Click_1(object sender, EventArgs e)
        {
            if (cmbMaDM.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục!");
                return;
            }

            bool ok = bll.Them(
                txtMaMH.Text.Trim(),
                cmbMaDM.SelectedValue.ToString().Trim(),
                txtTenMH.Text.Trim(),
                numDonGia.Value,
                numSoLuongTon.Value
            );

            if (ok)
            {
                MessageBox.Show("Thêm thành công!");

                LoadMatHang();
                LoadTreeView();
                XoaForm();
            }
        }

        // ── Xóa ────────────────────────────────────────────────────
        private void btnxoa_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMH.Text))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần xóa!");
                return;
            }

            DialogResult rs = MessageBox.Show(
                $"Xác nhận xóa '{txtTenMH.Text}' ?",
                "Cảnh báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (rs == DialogResult.Yes)
            {
                bool ok = bll.Xoa(txtMaMH.Text.Trim());

                if (ok)
                {
                    MessageBox.Show("Xóa thành công!");

                    LoadMatHang();
                    LoadTreeView();
                    XoaForm();
                }
            }
        }

        // ── Sửa ────────────────────────────────────────────────────
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (cmbMaDM.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục!");
                return;
            }

            bool ok = bll.Sua(
                txtMaMH.Text.Trim(),
                cmbMaDM.SelectedValue.ToString().Trim(),
                txtTenMH.Text.Trim(),
                numDonGia.Value,
                numSoLuongTon.Value
            );

            if (ok)
            {
                MessageBox.Show("Sửa thành công!");

                LoadMatHang();
                LoadTreeView();
                XoaForm();
            }
        }

        // ── Tìm kiếm ───────────────────────────────────────────────
        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string kw = txtTimKiem.Text.Trim();

            DataTable dt = string.IsNullOrWhiteSpace(kw)
                ? bll.GetAllMatHang()
                : bll.TimKiem(kw);

            dgvMatHang.DataSource = dt;

            DatTenCot();

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtMaMH.Text = row["maMH"].ToString().Trim();
                txtTenMH.Text = row["tenMH"].ToString().Trim();

                numDonGia.Value =
                    row["donGia"] != DBNull.Value
                    ? Convert.ToDecimal(row["donGia"])
                    : 0;

                numSoLuongTon.Value =
                    row["soLuongTon"] != DBNull.Value
                    ? Convert.ToDecimal(row["soLuongTon"])
                    : 0;

                cmbMaDM.SelectedValue =
                    row["maDM"].ToString().Trim();
            }
            else
            {
                MessageBox.Show("Không tìm thấy mặt hàng!");
                XoaForm();
            }
        }

        // ── Enter để tìm ───────────────────────────────────────────
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btntimkiem_Click(sender, e);
            }
        }

        // ── Click TreeView ─────────────────────────────────────────
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;

            // Node cha = Danh mục
            if (node.Parent == null)
            {
                string maDM = node.Tag.ToString();

                dgvMatHang.DataSource =
                    bll.GetMatHangTheoDanhMuc(maDM);

                DatTenCot();
                XoaForm();
            }
            else
            {
                // Node con = Mặt hàng
                string maMH = node.Tag.ToString();

                DataTable dt = bll.TimKiem(maMH);

                dgvMatHang.DataSource = dt;

                DatTenCot();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    txtMaMH.Text =
                        row["maMH"].ToString().Trim();

                    txtTenMH.Text =
                        row["tenMH"].ToString().Trim();

                    numDonGia.Value =
                        row["donGia"] != DBNull.Value
                        ? Convert.ToDecimal(row["donGia"])
                        : 0;

                    numSoLuongTon.Value =
                        row["soLuongTon"] != DBNull.Value
                        ? Convert.ToDecimal(row["soLuongTon"])
                        : 0;

                    cmbMaDM.SelectedValue =
                        row["maDM"].ToString().Trim();
                }
            }
        }
    }
}