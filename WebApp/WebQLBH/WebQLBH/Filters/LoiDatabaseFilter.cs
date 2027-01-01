using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.SqlClient;

namespace WebQLBH.Filters
{
    // Xóa dữ liệu đang được dùng, trùng dữ liệu... thì báo lỗi ở trang danh sách thay vì hiện trang lỗi
    public class LoiDatabaseFilter : IExceptionFilter
    {
        private readonly ITempDataDictionaryFactory _tempData;
        public LoiDatabaseFilter(ITempDataDictionaryFactory tempData) => _tempData = tempData;

        public void OnException(ExceptionContext context)
        {
            if (!HttpMethods.IsPost(context.HttpContext.Request.Method)) return;

            var loi = context.Exception as SqlException ?? context.Exception.InnerException as SqlException;
            string? thongBao = loi?.Number switch
            {
                547 => "Không thực hiện được vì dữ liệu này đang được dùng ở nơi khác hoặc giá trị không hợp lệ!",
                2601 or 2627 => "Dữ liệu này đã tồn tại!",
                50000 => loi.Message, // thông báo từ RAISERROR trong thủ tục
                _ => null
            };
            if (thongBao == null) return;

            var tempData = _tempData.GetTempData(context.HttpContext);
            tempData["ErrorMessage"] = thongBao;
            tempData.Save();

            context.Result = new RedirectToActionResult("Index", context.ActionDescriptor.RouteValues["controller"], null);
            context.ExceptionHandled = true;
        }
    }
}
