// FitTrack – közös fejléc (név, monogram, kijelentkezés) és értesítés

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('[data-ft-name]').forEach((el) => { el.textContent = FT.displayName(); });
    document.querySelectorAll('[data-ft-initials]').forEach((el) => { el.textContent = FT.initials(); });

    document.querySelectorAll('[data-ft-logout]').forEach((el) => {
        el.addEventListener('click', (event) => {
            event.preventDefault();
            FT.logout();
            location.href = 'index.html';
        });
    });
});

/** Rövid értesítés a képernyő alján (Bootstrap toast) */
function showToast(message) {
    let holder = document.getElementById('ftToasts');
    if (!holder) {
        holder = document.createElement('div');
        holder.id = 'ftToasts';
        holder.className = 'toast-container position-fixed bottom-0 end-0 p-3';
        document.body.appendChild(holder);
    }
    const toast = document.createElement('div');
    toast.className = 'toast align-items-center';
    toast.setAttribute('role', 'status');
    toast.innerHTML = '<div class="d-flex"><div class="toast-body">' + FT.esc(message) +
        '</div><button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Bezárás"></button></div>';
    holder.appendChild(toast);
    const instance = bootstrap.Toast.getOrCreateInstance(toast, { delay: 3000 });
    toast.addEventListener('hidden.bs.toast', () => toast.remove());
    instance.show();
}
