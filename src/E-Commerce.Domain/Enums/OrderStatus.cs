namespace E_Commerce.Domain.Enums;

public enum OrderStatus
{
    Pending,            // vừa checkout, chưa xử lý
    Processing,         // đóng gói
    Shipped,            // đang giao
    Delivered,          // giao thành công
    Completed,          // hoàn tất (hết khiếu nại)
    Cancelled           // bị hủy
}
