using Microsoft.AspNetCore.Http;

namespace WebQLBH.Helpers
{
    public static class RoleHelper
    {
        public static string? GetRole(HttpContext context) =>
            context.Session.GetString("UserRole");

        public static bool IsAdmin(HttpContext context) =>
            GetRole(context) == "Admin";

        public static bool IsStaff(HttpContext context) =>
            GetRole(context) == "Staff";

        public static bool IsStaffOrAdmin(HttpContext context) =>
            IsAdmin(context) || IsStaff(context);

        public static bool IsCustomer(HttpContext context) =>
            GetRole(context) == "Customer";
    }
}
