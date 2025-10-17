using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace GameDuaXe
{
    public partial class frmRank : Form
    {
        public frmRank()
        {
            InitializeComponent();
        }

        private DataTable GetData()
        {
            string strSQL = @"SELECT TOP 10 TaiKhoan AS [Nguoi choi], Diem AS [Diem so]
                              FROM NguoiChoi ORDER BY Diem DESC";
            return ConnectSQL.Load(strSQL);
        }

        private void XuatExcel()
        {
            try
            {
                DataTable dt = GetData();
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Khong co du lieu de xuat!");
                    return;
                }
                //Tạo Excel
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook wb = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet ws = wb.ActiveSheet;
                ws.Name = "Bang Xep Hang";
                //Ghi tiêu đề cột
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1] = dt.Columns[i].ColumnName;
                }
                //Ghi dữ liệu từng dòng
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        ws.Cells[i + 2, j + 1] = dt.Rows[i][j]?.ToString();
                    }
                }
                //Đường dẫn lưu file (ngay trên Desktop cho dễ thấy)
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktop, "rank.xlsx");
                wb.SaveAs(filePath);
                wb.Close();
                excelApp.Quit();
                //Mở file sau khi xuất
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat file Excel: " + ex.Message);
            }
        }
        private void frmRank_Load(object sender, EventArgs e)
        {
            XuatExcel();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
