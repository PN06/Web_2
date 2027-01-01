// Dùng chung cho mọi trang khách hàng có thẻ sản phẩm (_ProductCard).
// Menu mobile do Bootstrap collapse xử lý qua data-bs-toggle, không cần thêm code ở đây.

// 1. Nút - / + số lượng trên thẻ sản phẩm
document.addEventListener('click', function (e) {
    if (e.target.classList.contains('js-qty-minus') || e.target.classList.contains('js-qty-plus')) {
        const group = e.target.closest('.input-group');
        if (!group) return;
        const input = group.querySelector('.js-qty-input');
        if (!input) return;

        let val = parseInt(input.value, 10) || 1;
        if (e.target.classList.contains('js-qty-minus')) {
            val = Math.max(1, val - 1);
        } else {
            val = Math.min(99, val + 1);
        }
        input.value = val;
    }
});

// 2. Chặn ngay khi Admin/Nhân viên bấm vào "Thêm giỏ" hoặc "Đặt mua ngay"
document.addEventListener('click', function (e) {
    const btn = e.target.closest('.js-add-to-cart-form button[type="submit"]');
    if (!btn) return;

    const form = btn.closest('.js-add-to-cart-form');
    if (form && form.dataset.isInternal === 'true') {
        e.preventDefault();
        e.stopPropagation();

        const warn = form.querySelector('.js-admin-warning');
        if (warn) {
            warn.classList.remove('d-none');
            clearTimeout(warn._timer);
            warn._timer = setTimeout(() => warn.classList.add('d-none'), 3500);
        }
    }
}, true);

// 3. Thêm giỏ hàng bằng AJAX cho Khách hàng (giữ nguyên vị trí cuộn trang)
document.addEventListener('submit', async function (e) {
    const form = e.target.closest('.js-add-to-cart-form');
    if (!form) return;

    if (form.dataset.isInternal === 'true') {
        e.preventDefault();
        return;
    }

    // Nếu bấm nút "Đặt mua ngay" thì để trình duyệt chuyển sang trang đặt hàng bình thường
    const submitter = e.submitter;
    if (submitter && submitter.dataset.redirect === 'true') return;

    e.preventDefault();

    const btn = submitter || form.querySelector('button[type="submit"]');
    const oldHtml = btn ? btn.innerHTML : '';
    if (btn) btn.disabled = true;

    try {
        const params = new URLSearchParams(new FormData(form));
        const res = await fetch(`${form.action}?${params.toString()}`, {
            method: 'GET',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (res.ok) {
            const data = await res.json();
            const badge = document.querySelector('.c-cart-badge');
            if (badge) badge.textContent = data.tongSoLuong;

            if (btn) {
                btn.innerHTML = '<i class="bi bi-check2 me-1"></i>Đã thêm';
                setTimeout(() => {
                    btn.innerHTML = oldHtml;
                    btn.disabled = false;
                }, 1000);
            }
        } else if (btn) {
            btn.disabled = false;
        }
    } catch (err) {
        console.error('Lỗi thêm giỏ hàng:', err);
        if (btn) btn.disabled = false;
    }
});
