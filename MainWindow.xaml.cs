using System;
using System.Collections.Generic;
using System.Windows;

namespace QuanLyPhongTro_KhoiNe
{
    public partial class MainWindow : Window
    {
        private List<KhachThue> dsKhach = new List<KhachThue>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra nhập liệu
                if (string.IsNullOrWhiteSpace(txtTen.Text))
                    throw new Exception("Họ tên khách thuê không được để trống!");

                // Ép kiểu dữ liệu số
                double gia = double.Parse(txtGia.Text);
                double dienNuoc = double.Parse(txtDienNuoc.Text);

                // Tạo đối tượng mới
                KhachThue khachMoi = new KhachThue(
                    txtTen.Text,
                    txtCCCD.Text,
                    txtPhong.Text,
                    gia,
                    dienNuoc
                );

                // Thêm vào danh sách và làm mới bảng hiển thị
                dsKhach.Add(khachMoi);
                dgDanhSach.ItemsSource = null;
                dgDanhSach.ItemsSource = dsKhach;

                // Xóa dữ liệu cũ trên form
                txtTen.Clear(); txtCCCD.Clear(); txtPhong.Clear(); txtGia.Clear(); txtDienNuoc.Clear();

                MessageBox.Show("Đã thêm khách thuê thành công!", "Thông báo");
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Giá thuê và Điện nước phải là con số!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thông báo: " + ex.Message);
            }
        }
    }
}