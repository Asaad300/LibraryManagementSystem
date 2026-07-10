// ── Global modal helpers ──────────────────────────────────────────────────────

/**
 * Opens a modal by adding the 'show' class.
 * @param {string} id - The element id of the modal div.
 */
function openModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.add('show');
}

/**
 * Closes a modal by removing the 'show' class.
 * @param {string} id - The element id of the modal div.
 */
function closeModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.remove('show');
}

// Close any modal when the user clicks outside its content box
document.addEventListener('click', function (e) {
    document.querySelectorAll('.modal.show').forEach(function (modal) {
        if (e.target === modal) modal.classList.remove('show');
    });
});

// Auto-dismiss alert toasts after 5 seconds
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.alert').forEach(function (alert) {
        setTimeout(function () {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity    = '0';
            setTimeout(function () { alert.remove(); }, 500);
        }, 5000);
    });
});
