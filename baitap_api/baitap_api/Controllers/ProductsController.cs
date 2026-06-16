using Microsoft.AspNetCore.Mvc;
using baitap_api.Models;
using System.Collections.Generic;
using System.Linq;

namespace baitap_api.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        // 1. HÀM NÀY SẼ GIẢI QUYẾT LỖI 404 KHI GỌI /api/products
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            return Ok(_products);
        }

        // 2. HÀM THÊM MỚI SẢN PHẨM
        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        // 3. HÀM LẤY CHI TIẾT 1 SẢN PHẨM
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Lỗi: ID phải là số nguyên dương." });
            }

            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm với ID này." });
            }

            return Ok(product);
        }
    }
}