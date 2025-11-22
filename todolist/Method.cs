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
            6. Tick hoàn thành công việc
            7. Lọc và hiển thị công việc chưa hoàn thành.
            8. Lọc và hiển thị công việc đã hoàn thành.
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
        // dùng được do xài dynamic không kiểm tra tại runtime 
        // Khi chạy chương trình (runtime), CLR sẽ:

        // Xem object thực tế là gì

        // Kiểm tra object đó có thuộc tính maCongViec, tenCongViec, trangThai không

        // Nếu có → truy cập thành công

        // Nếu không → ném RuntimeBinderException
        foreach (dynamic item in lstCongViec)
        {
            Console.Write($@"
                {item.maCongViec} - {item.tenCongViec} - {item.trangThai}            
            ");
        }
    }


    public static void xoaCongViec(ref List<object> lstCongViec)
    {
        Console.WriteLine($@"Nhập vào mã công việc cần xóa :");
        int maCongViecCanXoa = Convert.ToInt32(Console.ReadLine());

        int indexXoa = lstCongViec.FindIndex((dynamic item) => item.maCongViec == maCongViecCanXoa);

        // Nếu tìm thấy thì index khác -1 
        if (indexXoa != -1)
        {
            lstCongViec.RemoveAt(indexXoa);
            Console.WriteLine($@"Xóa thành công");
        }
        else
        {
            Console.WriteLine($@"Không tìm thấy mã công việc tương ứng");
        }
    }


    public static void capNhatThongTin(ref List<object> lstCongViec)
    {
        Console.WriteLine($@"Nhập mã công việc cần thay đổi :");
        int maCongViec = Convert.ToInt32(Console.ReadLine());

        int indexUpdate = lstCongViec.FindIndex((dynamic x) => x.maCongViec == maCongViec);

        if (indexUpdate != -1)
        {
            bool trangThai = ((dynamic)lstCongViec[indexUpdate]).trangThai;
            lstCongViec[indexUpdate] = new
            {
                maCongViec = maCongViec,
                tenCongViec = Console.ReadLine(),
                trangThai = trangThai
            };

        }
        else
        {
            Console.WriteLine($@"Không tìm thấy công việc tương ứng");
        }

    }

    public static void timKiemCongViecTheoTen(List<object> lstCongViec)
    {
        Console.WriteLine($@"Nhập vào tên công việc cần tìm");
        string tuKhoa = Console.ReadLine();

        List<object> lstCongViecTimKiem = lstCongViec.FindAll((dynamic item) => item.tenCongViec.ToLower().Contains(tuKhoa));

        if (lstCongViecTimKiem.Count() > 0)
        {
            foreach (dynamic item in lstCongViecTimKiem)
            {
                Console.WriteLine($@"{item.maCongViec} - {item.tenCongViec} - {item.trangThai}");
            }
        }
        else
        {
            Console.WriteLine($@"Không tìm thấy công việc nào chứa từ khóa");
        }
    }

    public static void tickHoanThanhCongViec(ref List<object> lstCongViec)
    {
        Console.WriteLine($@"Nhập mã công việc cần thay đổi :");
        int maCongViec = Convert.ToInt32(Console.ReadLine());

        int indexUpdate = lstCongViec.FindIndex((dynamic x) => x.maCongViec == maCongViec);

        if (indexUpdate != -1)
        {
            bool trangThai = ((dynamic)lstCongViec[indexUpdate]).trangThai;
            lstCongViec[indexUpdate] = new
            {
                maCongViec = maCongViec,
                tenCongViec = ((dynamic)lstCongViec[indexUpdate]).tenCongViec,
                trangThai = true
            };

        }
        else
        {
            Console.WriteLine($@"Không tìm thấy công việc tương ứng");
        }
    }

    //    public static void SapXep

}