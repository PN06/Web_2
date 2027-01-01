using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebQLBH.Filters
{
    public class RoleAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string[] _allowedRoles;

        public RoleAuthorizeAttribute(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(role))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_allowedRoles.Length > 0 && !_allowedRoles.Contains(role))
            {
                if (context.Controller is Controller ctrl)
                    ctrl.TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào chức năng này!";

                if (role == "Customer")
                    context.Result = new RedirectToActionResult("Index", "Home", null);
                else
                    context.Result = new RedirectToActionResult("Index", "Admin", null);
            }

            base.OnActionExecuting(context);
        }
    }
}