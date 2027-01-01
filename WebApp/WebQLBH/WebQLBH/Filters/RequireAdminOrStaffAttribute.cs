using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebQLBH.Filters
{
	// Ràng buộc: Chỉ Admin hoặc Staff mới được truy cập
	public class RequireAdminOrStaffAttribute : ActionFilterAttribute
	{
		public override void OnActionExecuting(ActionExecutingContext context)
		{
			var userRole = context.HttpContext.Session.GetString("UserRole");

			// 1. Chưa đăng nhập -> đẩy về trang Đăng nhập
			if (string.IsNullOrEmpty(userRole))
			{
				context.Result = new RedirectToActionResult("Login", "Account", null);
				return;
			}

			// 2. Là Customer (khách hàng) cố tình gõ URL vào trang quản trị -> đẩy về Trang chủ
			if (userRole != "Admin" && userRole != "Staff")
			{
				context.Result = new RedirectToActionResult("Index", "Home", null);
				return;
			}

			base.OnActionExecuting(context);
		}
	}
}
