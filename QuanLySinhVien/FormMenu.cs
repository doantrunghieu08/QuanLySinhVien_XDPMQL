namespace QuanLySinhVien
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void ChucNangItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Form frm = new Form();
            switch (e.ClickedItem.Name)
            {
                case "KhoaItem":
                    FormQuanLyKhoa formQuanLyKhoa = new FormQuanLyKhoa();
                    frm = formQuanLyKhoa;
                    break;
                case "SinhVienItem":
                    FormQuanLySinhVien formQuanLySinhVien = new FormQuanLySinhVien();
                    frm = formQuanLySinhVien;
                    break;
                case "MonHocItem":
                    FormMonHoc formMonHoc = new FormMonHoc();
                    frm = formMonHoc;
                    break;
                case "NhapDiemItem":
                    FormNhapDiem formNhapDiem = new FormNhapDiem();
                    frm = formNhapDiem;
                    break;
            }
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
            frm.BringToFront();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
