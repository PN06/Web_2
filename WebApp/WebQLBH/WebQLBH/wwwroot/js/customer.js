document.addEventListener("DOMContentLoaded", function() {
    // Mở/đóng menu trên thiết bị di động
    const mobileMenuBtn = document.getElementById("btnCustomerMobileMenu");
    const navCollapse = document.getElementById("customerNavCollapse");

    if (mobileMenuBtn && navCollapse) {
        mobileMenuBtn.addEventListener("click", function() {
            navCollapse.classList.toggle("d-none");
        });
    }
});