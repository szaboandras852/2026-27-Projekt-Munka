// FitTrack – közös JavaScript a fő oldalakhoz
// (a felugró ablakot és a menüt a Bootstrap saját JS-e kezeli)

document.addEventListener('DOMContentLoaded', () => {

    // ---------- Kezdőlap: sorozatok ----------

    // Pipa gomb: kész / nincs kész (az új sorokra is működik)
    document.addEventListener('click', (event) => {
        const check = event.target.closest('.ft-set-check');
        if (check) {
            check.classList.toggle('completed');
        }
    });

    // Új sorozat hozzáadása
    document.querySelectorAll('.ft-btn-add-set').forEach((button) => {
        button.addEventListener('click', () => {
            const tbody = button.previousElementSibling.querySelector('tbody');
            const row = tbody.insertRow();
            row.innerHTML =
                '<td><b>' + tbody.rows.length + '</b></td>' +
                '<td class="text-body-secondary">—</td>' +
                '<td><input class="form-control ft-set-input" value="0"></td>' +
                '<td><input class="form-control ft-set-input" value="0"></td>' +
                '<td><button class="ft-set-check" type="button">✓</button></td>';
        });
    });

    // Edzés befejezése
    document.getElementById('finishWorkout')?.addEventListener('click', () => {
        alert('Az edzés mentve!');
    });

    // ---------- Edzésnapló: keresés és szűrés ----------
    const logSearch = document.getElementById('q');
    const logFilter = document.getElementById('f');

    function filterLog() {
        const text = logSearch.value.toLowerCase();
        document.querySelectorAll('#rows tr').forEach((row) => {
            const match = row.innerText.toLowerCase().includes(text) &&
                (!logFilter.value || row.innerText.includes(logFilter.value));
            row.classList.toggle('d-none', !match);
        });
    }

    if (logSearch && logFilter) {
        logSearch.addEventListener('input', filterLog);
        logFilter.addEventListener('change', filterLog);
    }

    // ---------- Gyakorlatok: keresés és szűrés ----------
    const exSearch = document.getElementById('eq');
    const exFilter = document.getElementById('ef');

    function filterExercises() {
        const text = exSearch.value.toLowerCase();
        document.querySelectorAll('#elist [data-m]').forEach((col) => {
            const match = col.innerText.toLowerCase().includes(text) &&
                (!exFilter.value || col.dataset.m === exFilter.value);
            col.classList.toggle('d-none', !match);
        });
    }

    if (exSearch && exFilter) {
        exSearch.addEventListener('input', filterExercises);
        exFilter.addEventListener('change', filterExercises);
    }
});
