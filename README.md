Video demo chạy Postman: https://drive.google.com/file/d/11QKmNZSaHxWhnv2fVO-lzFtmbVqxpxrv/view?usp=sharing

# Hướng dẫn kết nối API Quản lý Sản phẩm

Base URL: `https://localhost:<port-cua-ban>`

## 1. Thêm mới sản phẩm
* **Endpoint:** `/api/products`
* **Method:** `POST`
* **Headers:** `Content-Type: application/json`
* **Body (JSON):**
  ```json
  {
    "name": "Tên sản phẩm (tối thiểu 3 ký tự)",
    "price": 100.5 (Số lớn hơn 0)
  }
