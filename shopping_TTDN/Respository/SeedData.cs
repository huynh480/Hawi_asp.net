using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;

namespace shopping_TTDN.Respository
{
    public class SeedData
    {
        public static void SeedingData(DataContext Context)
        {
            Context.Database.Migrate();
            if (!Context.Products.Any())
            {
                // 1. Tạo Danh mục (Categories)
                var tieuThuyet = new CategoryModel { Name = "Tiểu thuyết", Slug = "tieu-thuyet", Description = "Các tác phẩm văn học kinh điển", Status = 1 };
                var kinhTe = new CategoryModel { Name = "Sách Kinh tế", Slug = "sach-kinh-te", Description = "Sách dạy làm giàu, quản trị", Status = 1 };
                var thieuNhi = new CategoryModel { Name = "Thiếu nhi", Slug = "thieu-nhi", Description = "Truyện tranh và sách cho bé", Status = 1 };
                // 2 . Tạo Nhà xuất bản (Publishers)
                var NhaNam = new PublisherModel
                {
                    Name = " Nha Nam",
                    Description = "Nhà xuất bản Nha Nam là một trong những nhà xuất bản hàng đầu tại Việt Nam, chuyên về sách văn học và nghệ thuật. Được thành lập vào năm 2002, nhà xuất bản này đã nhanh chóng trở thành một biểu tượng trong việc cung cấp những tác phẩm chất lượng cao cho độc giả yêu thích văn học. Với một loạt các thể loại từ tiểu thuyết, truyện ngắn, thơ ca đến sách nghệ thuật, Nha Nam đã đóng góp rất lớn vào việc phát triển văn hóa đọc tại Việt Nam.",
                    Slug = "nha-nam",
                    Status = 1
                };
                var nxbTre = new PublisherModel { Name = "Trẻ", Slug = "nxb-tre", Description = "Nuôi dưỡng tâm hồn", Status = 1 }; 
                PublisherModel KimDong = new PublisherModel
                
                {
                    Name = "Kim Đồng",
                    Description = "Nhà xuất bản Kim Đồng là một trong những nhà xuất bản hàng đầu tại Việt Nam, chuyên về sách thiếu nhi và văn học trẻ em. Được thành lập vào năm 1957, nhà xuất bản này đã trở thành một biểu tượng trong việc cung cấp những tác phẩm chất lượng cao cho độc giả nhỏ tuổi. Với một loạt các thể loại từ truyện tranh, tiểu thuyết, sách giáo dục đến sách nghệ thuật, Kim Đồng đã đóng góp rất lớn vào việc phát triển văn hóa đọc cho trẻ em Việt Nam.",
                    Slug = "kim-dong",
                    Status = 1
                };
                //3. Tạo Sản phẩm (Products)
                Context.Products.AddRange(
                    new ProductModel
                    {
                        Name = "Nhà Giả Kim",
                        Slug = "nha-gia-kim",
                        Description = "Cuốn sách bán chạy nhất chỉ sau Kinh thánh.",
                        Price = 79000,
                        Author = "Paulo Coelho",
                        Image = "nha-gia-kim.jpg",
                        Category = tieuThuyet,
                        Publisher = NhaNam
                    },
                new ProductModel
                {
                    Name = "Đắc Nhân Tâm",
                    Slug = "dac-nhan-tam",
                    Description = "Nghệ thuật thu phục lòng người.",
                    Price = 85000,
                    Author = "Dale Carnegie",
                    Image = "dac-nhan-tam.jpg",
                    Category = kinhTe,
                    Publisher = nxbTre
                },
                new ProductModel
                {
                    Name = "Doraemon Tập 1",
                    Slug = "doraemon-tap-1",
                    Description = "Chú mèo máy đến từ tương lai.",
                    Price = 25000,
                    Author = "Fujiko F. Fujio",
                    Image = "doraemon-1.jpg",
                    Category = thieuNhi,
                    Publisher = KimDong
                }

                );
                Context.SaveChanges();

            }

        }

       
    }
}
