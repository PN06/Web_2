document.addEventListener("DOMContentLoaded", function() {
    const toggleBtn = document.getElementById("btnToggleSidebar");
    const sidebar = document.getElementById("adminSidebar");

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener("click", function() {
            if (window.innerWidth < 992) {
                sidebar.classList.toggle("mobile-open");
            } else {
                sidebar.classList.toggle("collapsed");
                localStorage.setItem("admin_sidebar_collapsed", sidebar.classList.contains("collapsed"));
            }
        });

        // Khôi phục trạng thái thu gọn trên Desktop
        if (window.innerWidth >= 992 && localStorage.getItem("admin_sidebar_collapsed") === "true") {
            sidebar.classList.add("collapsed");
        }
    }
});