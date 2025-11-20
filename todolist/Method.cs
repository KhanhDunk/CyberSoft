public class Method
{

    public static void HienThiMenuChucNang()
    {
        Console.WriteLine($@"
        ------------- Hãy chọn 1 trong những chức năng sau của todoapp -----------------
            1. Thêm công việc vào danh sách.
            2. Hiển thị danh sách công việc.
            3. Cập nhật thông tin công việc (tên, mô tả, ngày đến hạn, trạng thái).
            4. Xóa công việc theo tên công việc.
            5. Tìm kiếm công việc theo tên công việc.
            6. Lọc và hiển thị công việc chưa hoàn thành.
            7. Lọc và hiển thị công việc đã hoàn thành.
            8. Sắp xếp danh sách công việc theo ngày đến hạn (từ sớm đến muộn).
            9. Thoát
        ");
    }

    public static void ThemCongViecVaoDanhSach(ref List<object> lstCongViec)
    {
        //thêm công việc vào list
        Console.WriteLine($@"Nhập vào mã công việc: ");
        int maCongViec = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($@"Nhập vào tên việc: ");
        string tenCongViec = Console.ReadLine();
        bool trangThai = false; //Mặc định mới nhập là chưa làm
        //Sau khi đã có 3 thông tin từ người dùng nhập => đưa vào list
        var obCongViec = new
        {
            maCongViec = maCongViec,
            tenCongViec = tenCongViec,
            trangThai = trangThai
        };
        // obCongViec =  {"maCongViec":1,"tenCongViec":"An Sang","trangThai":false}

        //Đưa object công việc vào list
        lstCongViec.Add(obCongViec);


    }

    public static void hienThiCongViec(List<object> lstCongViec)
    {
        foreach(dynamic item in lstCongViec )
        {
            Console.Write($@"
                {item.maCongViec} - {item.tenCongViec} - {item.trangThai}            
            ");
        }
    }


    public static void xoaCongViec(ref List<object> lstCongViec, int maCongViec)
    {
        Console.WriteLine($@"Nhập vào mã công việc cần xóa :");
        int maCongViecCanXoa = Convert.ToInt32(Console.ReadLine()); 

        
    }


}