#region Tính chỉ số BMI 
// Console.WriteLine($@"Vui lòng nhập cân nặng:");
// double weight = double.Parse(Console.ReadLine());

// Console.WriteLine($@"Vui lòng nhập chiều cao:");
// double height = double.Parse(Console.ReadLine());

// double bmi = weight / (height * height);
// Console.WriteLine($@"Chỉ số BMI của bạn là: {bmi}");
#endregion


#region Bài 01
// Console.WriteLine($@"Mời bạn nhập số ngày :");

// int day = int.Parse(Console.ReadLine());

// int soTuan = day / 7; // Lấy phần nguyên 
// int soNgayConLai = day % 7; // Lấy phần dư 

// Console.WriteLine($@"Số tuần là: {soTuan}, Số ngày còn lại là: {soNgayConLai}");
#endregion

#region Bài 02
// Console.WriteLine($@"Mời ban nhập tổng tiền đơn hàng :");
// double tongTien = double.Parse(Console.ReadLine());

// Console.WriteLine($@"Mời bạn nhập % giảm giá :");
// double giamGia = double.Parse(Console.ReadLine());

// if (giamGia < 0 || giamGia > 100)
// {
//     Console.WriteLine($@"% giảm giá không hợp lệ");
//     return;
// }

// double thanhTien = tongTien * giamGia / 100;
// Console.WriteLine($@"Thành tiền sau khi giảm giá là : {thanhTien}");

// double sauGiamGia = tongTien - thanhTien;
// Console.WriteLine($@"Tổng tiền sau khi giảm giá là : {sauGiamGia}");

#endregion


#region Bài 03
// Console.WriteLine($@"Mời bạn nhập thời gian :");

// int time = int.Parse(Console.ReadLine());

// int time2 = time / 60;
// int time3 = time % 60;

// Console.WriteLine($@"Thời gian là : {time2} giờ {time3} phút");
#endregion


#region Bài 04
// Console.WriteLine($@"Mời bạn nhập số tiền :");

// double soTien = double.Parse(Console.ReadLine());

// double tienSauThue = soTien + ( soTien * (10.0 / 100));
// Console.WriteLine($@"Số tiền sau thuế là : {tienSauThue}");
#endregion


#region Bài 05 
// Console.WriteLine($@"Mời bạn nhập số tiền (USD) :");

// double money = double.Parse(Console.ReadLine());

// double chuyenDoi = money * 25000; 
// Console.WriteLine($@"Số tiền sau khi chuyển đổi là : {chuyenDoi} VND");
#endregion

#region Bài 06
// Console.WriteLine($@"Vui lòng nhập vào số dư hiện tại :");
// double soDu = double.Parse(Console.ReadLine());

// Console.WriteLine($@"Vui lòng nhập vào số tiền muốn rút :");
// double soTienMuonRut = double.Parse(Console.ReadLine());

// if (soTienMuonRut > soDu)
// {
//     Console.WriteLine($@"Số tiền muốn rút vượt quá số dư hiện tại : {soDu}");
// }
// else
// {
//     double soDuConLai = soDu - soTienMuonRut;
//     Console.WriteLine($@"Số dư còn lại sau khi rút là : {soDuConLai}");
// }
#endregion

#region Bài 07 
// Console.WriteLine($@"Mời bạn nhập quãng đường (km) :");
// double quangDuong = double.Parse(Console.ReadLine());


// Console.WriteLine($@"Mời bạn nhập thời gian đã đi :");
// double thoiGian = double.Parse(Console.ReadLine());

// double vanToc = quangDuong / thoiGian;
// Console.WriteLine($@"Vận tốc của bạn là : {vanToc} km/h");
#endregion

#region Bài 08
// Console.WriteLine($@"Mời bạn nhận số :");
// double number = int.Parse(Console.ReadLine());

// Console.WriteLine($@"Mời bạn nhập tổng số :");
// double totalNumber = int.Parse(Console.ReadLine());

// if (totalNumber == 0)
// {
//     Console.WriteLine($@"Tổng số không hợp lệ");
// }
// else
// {
//     double tyLe = (number / totalNumber) * 100;
//     Console.WriteLine($@"Tỷ lệ là : {tyLe}%");
// }

#endregion

#region Bài 09
// Console.WriteLine($@"Mời bạn nhập vận tốc (km/h) :");
// double vanToc = double.Parse(Console.ReadLine());

// double vanTocMS = vanToc / 3.6; 

// Console.WriteLine($@"Vận tốc của bạn là : {vanTocMS} m/s");

#endregion

#region Bài 10 
Console.WriteLine($@"Mời bạn nhập vào số phút đã tập thể dục ");
int soPhut = int.Parse(Console.ReadLine());

Console.WriteLine($@"Mời bạn nhập loại hình luyện tập (1 - Chạy bộ, 2 - Bóng đá, 3 - Bóng rổ) : ");
string loaiHinh = Console.ReadLine().Trim();

int heSoCalo= loaiHinh switch
{
    "Chạy bộ" => 10,
    "Bóng đá" => 8,
    "Bóng rổ" => 6,
    _ => 0
    
};

if (heSoCalo == 0)
{
    Console.WriteLine($@"Loại hình luyện tập không hợp lệ");
}
else
{
    double caloTieuThu = (soPhut * heSoCalo);
    Console.WriteLine($@"Số calo tiêu thụ được là : {caloTieuThu} calo");
}   
#endregion


Console.ReadLine();