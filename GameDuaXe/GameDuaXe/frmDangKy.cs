using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameDuaXe
{
    public partial class frmDangKy : Form
    {
        public frmDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống");
                txtMatKhau.Focus();
                return;
            }
            if (txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                MessageBox.Show("Nhập lại mật khẩu không đúng");
                txtXacNhanMatKhau.Focus();
                return;
            }
            string strSQL = $@"INSERT INTO NguoiChoi(TaiKhoan, MatKhau, Diem)
                                VALUES(N'{txtTaiKhoan.Text}', N'{txtMatKhau.Text}', 0)";
            ConnectSQL.RunQuery(strSQL);
            MessageBox.Show("Chúc mừng bạn đã đăng ký tài khoản thành công");
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();  //Ẩn form game hiện tại
                frmDangNhap dn = new frmDangNhap();
                dn.Show();  //Quay lại menu
            }
            else
            {

            }
        }
    }
}
