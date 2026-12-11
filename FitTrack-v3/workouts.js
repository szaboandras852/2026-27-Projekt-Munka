// FitTrack – Edzéseim: tervezett edzések kipipálása, elvégzettek listája

document.addEventListener('DOMContentLoaded', () => {
    const plannedList = document.getElementById('plannedList');
    const doneRows = document.getElementById('doneRows');

    const findPlanned = (id) => {
        const list = FT.getPlanned();
        return { list, workout: list.find((w) => w.id === id) };
    };

    // ---------- Összesítő ----------
    function renderSummary() {
        const planned = FT.getPlanned();
        const completed = FT.getCompleted();
        const target = (FT.getProfile() || {}).weeklyTarget || 3;
        const thisWeek = completed.filter((w) => w.date >= FT.weekStart()).length;

        document.getElementById('sumPlanned').textContent = planned.length;
        document.getElementById('sumDone').textContent = completed.length;
        document.getElementById('badgePlanned').textContent = planned.length;
        document.getElementById('badgeDone').textContent = completed.length;
        document.getElementById('sumWeek').textContent = thisWeek + ' / ' + target;
        document.getElementById('sumWeekBar').style.width = Math.min(thisWeek / target, 1) * 100 + '%';
        document.getElementById('sumWeekText').textContent = thisWeek >= target ? 'Heti cél teljesítve! 🎉' : '';
    }

    // ---------- Tervezett edzések ----------
    function setsTable(workout, exIndex) {
        const ex = workout.exercises[exIndex];
        const rows = ex.sets.map((set, si) => `
            <tr>
                <td>${si + 1}</td>
                <td><input class="form-control ft-set-input" type="number" min="0" step="0.5" value="${set.kg}" data-w="${workout.id}" data-ex="${exIndex}" data-set="${si}" data-field="kg" aria-label="Kg"></td>
                <td><input class="form-control ft-set-input" type="number" min="0" value="${set.reps}" data-w="${workout.id}" data-ex="${exIndex}" data-set="${si}" data-field="reps" aria-label="Ismétlés"></td>
                <td><button class="ft-set-check ${set.done ? 'completed' : ''}" type="button" data-w="${workout.id}" data-ex="${exIndex}" data-set="${si}" data-check aria-label="Kész">✓</button></td>
            </tr>`).join('');
        return `
            <div class="ft-exercise p-3 mb-3">
                <div class="d-flex justify-content-between align-items-center mb-2 gap-2">
                    <span class="ft-exercise-name">${exIndex + 1}. ${FT.esc(ex.name)}</span>
                    <span class="badge rounded-pill ft-tag">${FT.esc(ex.muscle)}</span>
                </div>
                <table class="table table-borderless align-middle mb-0 ft-sets-table">
                    <thead><tr><th>SOROZAT</th><th>KG</th><th>ISMT.</th><th>KÉSZ</th></tr></thead>
                    <tbody>${rows}</tbody>
                </table>
            </div>`;
    }

    function renderPlanned() {
        const list = FT.getPlanned().slice().sort((a, b) => (a.date + a.time).localeCompare(b.date + b.time));
        if (list.length === 0) {
            plannedList.innerHTML = `
                <div class="ft-empty py-5">
                    <p class="mb-3">Nincs tervezett edzésed. Tervezd meg a következőt!</p>
                    <a class="btn btn-primary" href="tervezo.html">Edzés tervezése</a>
                </div>`;
            return;
        }
        const today = FT.todayISO();
        plannedList.innerHTML = list.map((w) => {
            const total = w.exercises.reduce((n, ex) => n + ex.sets.length, 0);
            const done = w.exercises.reduce((n, ex) => n + ex.sets.filter((s) => s.done).length, 0);
            const late = w.date < today;
            const badge = w.date === today ? 'Ma' : late ? 'Elmaradt' : FT.relativeDay(w.date);
            return `
                <div class="card ft-workout-card">
                    <div class="card-body">
                        <div class="card-header-row d-flex justify-content-between align-items-start gap-3">
                            <div>
                                <h2 class="fs-5 fw-bold mb-1">${FT.esc(w.name)}</h2>
                                <p class="text-body-secondary small mb-0">${FT.formatDate(w.date)} ${FT.esc(w.time || '')} • ${w.exercises.length} gyakorlat${w.note ? ' • ' + FT.esc(w.note) : ''}</p>
                            </div>
                            <span class="badge rounded-pill ${w.date === today ? 'ft-badge-live' : 'ft-badge-today'}">${badge}</span>
                        </div>
                        <div class="d-flex justify-content-between small mb-1"><span class="text-body-secondary">Haladás</span><b>${done} / ${total} sorozat</b></div>
                        <div class="progress mb-4" role="progressbar" aria-label="Haladás"><div class="progress-bar ft-gradient" style="width:${total ? (done / total) * 100 : 0}%"></div></div>
                        ${w.exercises.map((_, i) => setsTable(w, i)).join('')}
                        <div class="ft-done-row d-flex flex-column flex-md-row align-items-md-center gap-3">
                            <div class="d-flex align-items-center gap-2">
                                <label class="ft-mini-label" for="dur-${w.id}">Időtartam</label>
                                <input class="form-control ft-duration" type="number" min="1" max="600" id="dur-${w.id}" placeholder="perc">
                            </div>
                            <div class="form-check form-switch mb-0">
                                <input class="form-check-input" type="checkbox" role="switch" id="share-${w.id}" checked>
                                <label class="form-check-label small" for="share-${w.id}">Megosztom a közösségi téren</label>
                            </div>
                            <div class="d-flex gap-2 ms-md-auto">
                                <button class="btn btn-outline-secondary" type="button" data-delete="${w.id}">Törlés</button>
                                <button class="btn btn-success fw-bold" type="button" data-complete="${w.id}">✓ Edzés elvégezve</button>
                            </div>
                        </div>
                    </div>
                </div>`;
        }).join('');
    }

    // Sorozat adatainak módosítása (kg / ismétlés)
    plannedList.addEventListener('change', (event) => {
        const input = event.target;
        if (!input.dataset.field) return;
        const { list, workout } = findPlanned(input.dataset.w);
        workout.exercises[input.dataset.ex].sets[input.dataset.set][input.dataset.field] = Number(input.value);
        FT.savePlanned(list);
    });

    plannedList.addEventListener('click', (event) => {
        // Sorozat kipipálása
        const check = event.target.closest('[data-check]');
        if (check) {
            const { list, workout } = findPlanned(check.dataset.w);
            const set = workout.exercises[check.dataset.ex].sets[check.dataset.set];
            set.done = !set.done;
            FT.savePlanned(list);
            renderPlanned();
            return;
        }

        // Edzés törlése
        const del = event.target.closest('[data-delete]');
        if (del) {
            if (!confirm('Biztosan törlöd ezt a tervezett edzést?')) return;
            FT.savePlanned(FT.getPlanned().filter((w) => w.id !== del.dataset.delete));
            refresh();
            return;
        }

        // Edzés elvégezve → átkerül az elvégzettek közé
        const complete = event.target.closest('[data-complete]');
        if (complete) {
            const id = complete.dataset.complete;
            const { list, workout } = findPlanned(id);
            const anyDone = workout.exercises.some((ex) => ex.sets.some((s) => s.done));
            const exercises = workout.exercises.map((ex) => ({
                name: ex.name,
                muscle: ex.muscle,
                // ha egy sorozat sincs kipipálva, az egész edzést elvégzettnek vesszük
                sets: ex.sets.filter((s) => s.done || !anyDone).map((s) => ({ kg: s.kg, reps: s.reps })),
            })).filter((ex) => ex.sets.length > 0);

            const record = {
                id: workout.id,
                name: workout.name,
                date: FT.todayISO(),
                plannedDate: workout.date,
                duration: Number(document.getElementById('dur-' + id).value) || null,
                exercises,
            };
            record.volume = FT.workoutVolume(record);

            const completed = FT.getCompleted();
            completed.push(record);
            FT.saveCompleted(completed);
            FT.savePlanned(list.filter((w) => w.id !== id));

            if (document.getElementById('share-' + id).checked) {
                const parts = [exercises.length + ' gyakorlat'];
                if (record.volume > 0) parts.push(FT.formatKg(record.volume) + ' megmozgatva');
                if (record.duration) parts.push(record.duration + ' perc');
                FT.addPost('Elvégeztem: ' + record.name + ' 💪\n' + parts.join(' • '), 'Edzés kész');
            }

            refresh();
            showToast('Szép munka! Az edzés bekerült az elvégzettek közé.');
        }
    });

    // ---------- Elvégzett edzések ----------
    function renderDone() {
        const list = FT.getCompleted().slice().sort((a, b) => b.date.localeCompare(a.date));
        if (list.length === 0) {
            doneRows.innerHTML = '<tr><td colspan="6" class="text-body-secondary">Még nincs elvégzett edzésed.</td></tr>';
            return;
        }
        doneRows.innerHTML = list.map((w) => `
            <tr>
                <td>${FT.formatDate(w.date, { year: 'numeric', month: '2-digit', day: '2-digit' })}</td>
                <td>${FT.esc(w.name)}</td>
                <td>${w.exercises.length}</td>
                <td>${w.duration ? w.duration + ' perc' : '–'}</td>
                <td>${FT.formatKg(w.volume || 0)}</td>
                <td><span class="badge rounded-pill ft-status-done">Elvégezve</span></td>
            </tr>`).join('');
    }

    function refresh() {
        renderSummary();
        renderPlanned();
        renderDone();
    }

    refresh();
});
