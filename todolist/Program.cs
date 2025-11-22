
using System.ComponentModel;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;


namespace main
{
    class Program
    {
        public static void Main(string[] args)
        {


                List<object> lstToDo = new List<object>()
                {
                  new { maCongViec = 1, tenCongViec = "An sang" , trangThai = false },
                  new { maCongViec = 2, tenCongViec = "An trua" , trangThai = false }   
                };
    

           Console.WriteLine($"{JsonSerializer.Serialize(lstToDo)}");


            while (true)
            {

                Method.HienThiMenuChucNang();
                int chonChucNang = Convert.ToInt32(Console.ReadLine());

                switch (chonChucNang)
                {
                    case 1 :
                        {
                            Console.WriteLine($@"Chức năng thêm công việc vào danh sách :");
                            Method.ThemCongViecVaoDanhSach(lstCongViec : ref lstToDo);
                          
                        } ; break ; 

                    case 2 :
                        {
                            Console.WriteLine($@"-------Danh sách các công việc hiện tại-----------");
                           Method.hienThiCongViec(lstToDo);
                        } ; break ; 

                    case 3 :
                        {
                            Console.WriteLine($@"-----------Cập nhật công việc ------------------------------------");
                            Method.capNhatThongTin(lstCongViec : ref lstToDo);
                        };
                        break ;
                    case 4 :

                        {
                            Method.xoaCongViec(ref lstToDo); 
                        }; break ; 
                    case 5 :
                        {
                            Method.timKiemCongViecTheoTen(lstToDo); 
                        }; break ; 
                        case 6 :
                        {
                            Method.tickHoanThanhCongViec(ref lstToDo); 

                        }; break ; 
                    default:
                        {
                            Console.WriteLine($@"Có phải bạn muốn thoát ? Bấm phím 9 để thoát ");
                            chonChucNang = Convert.ToInt32(Console.ReadLine());
                        }
                        ; break ; 
                }



                if (chonChucNang == 9)
                {
                    break;
                }

            }
        }
    }
}