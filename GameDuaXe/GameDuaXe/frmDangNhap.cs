using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameDuaXe
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        public static string TaiKhoan;
        public static string MatKhau;
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Nếu chọn Yes thì thoát hẳn chương trình
                Application.Exit();
            }
            else
            {

            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                MessageBox.Show("Chưa nhập thông tin mã đăng nhập");
                txtTenDangNhap.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Chưa nhập thông tin mật khẩu");
                txtMatKhau.Focus();
                return;
            }
            string strSQL = $@"SELECT * FROM NguoiChoi WHERE TaiKhoan = N'{txtTenDangNhap.Text}' AND MatKhau = N'{txtMatKhau.Text}'";
            bool check = ConnectSQL.ExcuteReader_bool(strSQL);
            if (check)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide(); // Ẩn form đăng nhập
                TaiKhoan = txtTenDangNhap.Text;
                MatKhau = txtMatKhau.Text;
                frmMenu frm = new frmMenu();
                frm.ShowDialog();
                this.Close(); // Đóng hẳn form đăng nhập sau khi thoát màn hình chính
            }
            else
            {
                MessageBox.Show("Sai thông tin mã đăng nhập hoặc mật khẩu");
                txtTenDangNhap.Focus();
                return;
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy frm = new frmDangKy();
            frm.ShowDialog();
        }
    }
}
