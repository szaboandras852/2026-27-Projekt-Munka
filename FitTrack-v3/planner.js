// FitTrack – edzés tervezése

document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('planForm');
    const planList = document.getElementById('planList');
    const library = document.getElementById('library');
    const libSearch = document.getElementById('libSearch');
    const libFilter = document.getElementById('libFilter');
    const dateInput = document.getElementById('w-date');

    let plan = []; // { name, muscle, sets, reps, kg }

    dateInput.value = FT.todayISO();
    dateInput.min = FT.todayISO();

    // ---------- Gyakorlattár ----------
    function renderLibrary() {
        const text = libSearch.value.toLowerCase();
        const muscle = libFilter.value;
        const items = FT.EXERCISES.filter((ex) =>
            (ex.name + ' ' + ex.desc).toLowerCase().includes(text) && (!muscle || ex.muscle === muscle));

        library.innerHTML = items.length === 0
            ? '<div class="col-12"><div class="ft-empty">Nincs találat.</div></div>'
            : items.map((ex) => `
                <div class="col">
                    <div class="ft-lib-item d-flex align-items-center gap-2 h-100">
                        <div class="flex-grow-1">
                            <strong class="d-block">${FT.esc(ex.name)}</strong>
                            <small>${FT.esc(ex.desc)}</small>
                        </div>
                        <button class="ft-add-btn" type="button" data-add="${FT.esc(ex.name)}" aria-label="${FT.esc(ex.name)} hozzáadása">+</button>
                    </div>
                </div>`).join('');
    }

    library.addEventListener('click', (event) => {
        const button = event.target.closest('[data-add]');
        if (!button) return;
        const ex = FT.EXERCISES.find((e) => e.name === button.dataset.add);
        const cardio = ex.muscle === 'Kardió' || ex.name === 'Plank';
        plan.push({ name: ex.name, muscle: ex.muscle, sets: cardio ? 1 : 3, reps: cardio ? 1 : 10, kg: 0 });
        renderPlan();
    });

    libSearch.addEventListener('input', renderLibrary);
    libFilter.addEventListener('change', renderLibrary);

    // ---------- A tervezett gyakorlatok listája ----------
    function renderPlan() {
        document.getElementById('planCount').textContent = '(' + plan.length + ')';
        if (plan.length === 0) {
            planList.innerHTML = '<div class="ft-empty">Még nincs gyakorlat. Válassz alább a gyakorlattárból a <b>+</b> gombbal.</div>';
            return;
        }
        planList.innerHTML = plan.map((item, i) => `
            <div class="ft-plan-item">
                <div class="d-flex align-items-center gap-2 mb-2">
                    <span class="fw-bold">${i + 1}. ${FT.esc(item.name)}</span>
                    <span class="badge rounded-pill ft-tag">${FT.esc(item.muscle)}</span>
                    <button class="ft-remove ms-auto" type="button" data-remove="${i}" aria-label="Törlés">✕</button>
                </div>
                <div class="row g-2">
                    <div class="col-4">
                        <label class="ft-mini-label">Sorozat</label>
                        <input class="form-control" type="number" min="1" max="10" value="${item.sets}" data-i="${i}" data-field="sets">
                    </div>
                    <div class="col-4">
                        <label class="ft-mini-label">Ismétlés</label>
                        <input class="form-control" type="number" min="1" max="100" value="${item.reps}" data-i="${i}" data-field="reps">
                    </div>
                    <div class="col-4">
                        <label class="ft-mini-label">Súly (kg)</label>
                        <input class="form-control" type="number" min="0" max="500" step="0.5" value="${item.kg}" data-i="${i}" data-field="kg">
                    </div>
                </div>
            </div>`).join('');
    }

    planList.addEventListener('input', (event) => {
        const input = event.target;
        if (!input.dataset.field) return;
        plan[input.dataset.i][input.dataset.field] = Number(input.value);
    });

    planList.addEventListener('click', (event) => {
        const button = event.target.closest('[data-remove]');
        if (!button) return;
        plan.splice(Number(button.dataset.remove), 1);
        renderPlan();
    });

    // ---------- Közelgő edzések ----------
    function renderUpcoming() {
        const holder = document.getElementById('upcoming');
        const list = FT.getPlanned().slice().sort((a, b) => (a.date + a.time).localeCompare(b.date + b.time));
        if (list.length === 0) {
            holder.innerHTML = '<div class="ft-empty">Még nincs tervezett edzésed.</div>';
            return;
        }
        holder.innerHTML = list.slice(0, 5).map((w) => {
            const d = new Date(w.date + 'T00:00');
            return `
                <a class="ft-upcoming" href="edzeseim.html">
                    <span class="ft-date-chip"><b>${d.getDate()}</b><span>${d.toLocaleDateString('hu-HU', { month: 'short' })}</span></span>
                    <span class="flex-grow-1">
                        <span class="d-block fw-bold small">${FT.esc(w.name)}</span>
                        <span class="d-block text-body-secondary small">${FT.relativeDay(w.date)} ${FT.esc(w.time || '')} • ${w.exercises.length} gyakorlat</span>
                    </span>
                </a>`;
        }).join('');
    }

    // ---------- Mentés ----------
    form.addEventListener('submit', (event) => {
        event.preventDefault();
        const name = document.getElementById('w-name');
        if (!name.value.trim()) {
            name.classList.add('is-invalid');
            name.focus();
            return;
        }
        name.classList.remove('is-invalid');
        if (plan.length === 0) {
            showToast('Adj hozzá legalább egy gyakorlatot!');
            return;
        }

        const workout = {
            id: FT.uid(),
            name: name.value.trim(),
            date: dateInput.value || FT.todayISO(),
            time: document.getElementById('w-time').value,
            note: document.getElementById('w-note').value.trim(),
            createdAt: new Date().toISOString(),
            exercises: plan.map((item) => ({
                name: item.name,
                muscle: item.muscle,
                sets: Array.from({ length: Math.max(1, item.sets) }, () => ({ kg: item.kg, reps: item.reps, done: false })),
            })),
        };
        const planned = FT.getPlanned();
        planned.push(workout);
        FT.savePlanned(planned);

        form.reset();
        dateInput.value = FT.todayISO();
        plan = [];
        renderPlan();
        renderUpcoming();
        showToast('Edzés elmentve! Megtalálod az Edzéseim között.');
    });

    form.addEventListener('reset', () => {
        setTimeout(() => {
            plan = [];
            dateInput.value = FT.todayISO();
            renderPlan();
        });
    });

    renderLibrary();
    renderPlan();
    renderUpcoming();
});
