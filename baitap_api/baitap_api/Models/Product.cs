using System.ComponentModel.DataAnnotations;

namespace baitap_api.Models
{
    public class Product
    {
        public int Id { get; set; }

        // Yêu cầu: Bắt buộc, tối thiểu 3 ký tự
        [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
        [MinLength(3, ErrorMessage = "Tên sản phẩm phải có tối thiểu 3 ký tự.")]
        public string Name { get; set; }

        // Yêu cầu: Bắt buộc, giá trị phải lớn hơn 0
        [Required(ErrorMessage = "Giá sản phẩm không được để trống.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0.")]
        public decimal Price { get; set; }
    }
}