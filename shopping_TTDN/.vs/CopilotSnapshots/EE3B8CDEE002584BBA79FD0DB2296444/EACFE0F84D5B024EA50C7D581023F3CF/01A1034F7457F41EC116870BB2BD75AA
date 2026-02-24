using System.ComponentModel.DataAnnotations;

namespace shopping_TTDN.Models
{
    public class ProductModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập tên sách")]
        [MinLength(4, ErrorMessage = "Tên sách phải tối thiểu 4 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập mô tả sách")]
        [MinLength(4, ErrorMessage = "Mô tả phải tối thiểu 4 ký tự")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập slug")]
        public string Slug { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập giá sách")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập tên tác giả")]
        [MinLength(2, ErrorMessage = "Tên tác giả phải tối thiểu 2 ký tự")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Yêu cầu chọn danh mục")]
        public int CategoryId { get; set; }

        public string Image { get; set; }
        public CategoryModel Category { get; set; }

        [Required(ErrorMessage = "Yêu cầu chọn nhà xuất bản")]
        public int PublisherId { get; set; }

        public PublisherModel Publisher { get; set; }
    }
}
