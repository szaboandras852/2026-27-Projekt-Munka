// FitTrack – statisztikák: testsúly, célhoz mért haladás, edzések

document.addEventListener('DOMContentLoaded', () => {
    const $ = (id) => document.getElementById(id);
    const dateInput = $('wDate');
    dateInput.value = FT.todayISO();
    dateInput.max = FT.todayISO();

    function render() {
        const profile = FT.getProfile();
        const weights = FT.getWeights();
        const completed = FT.getCompleted();

        const start = profile.startWeight;
        const current = weights.length ? weights[weights.length - 1].kg : profile.weight;
        const goal = profile.goalWeight;
        const change = Math.round((current - start) * 10) / 10;

        // ---------- Kiemelt kártya ----------
        if (change < 0) {
            $('headLabel').textContent = 'Eddig ennyit fogytál 🎉';
            $('headNumber').textContent = FT.formatKg(-change);
            $('headText').textContent = 'Szuper munka! Tartsd a tempót, és rögzítsd a súlyodat hetente.';
        } else if (change > 0) {
            $('headLabel').textContent = 'Súlynövekedés a kezdés óta';
            $('headNumber').textContent = '+' + FT.formatKg(change);
            $('headText').textContent = profile.goal === 'izom'
                ? 'Jó úton haladsz az izomépítésben – figyelj a fehérjebevitelre!'
                : 'Ne add fel – a rendszeresség a kulcs. Minden edzés számít.';
        } else {
            $('headLabel').textContent = 'Súlyváltozás a kezdés óta';
            $('headNumber').textContent = '0 kg';
            $('headText').textContent = 'Rögzítsd rendszeresen a testsúlyodat, és itt látod a változást.';
        }

        const total = goal - start;
        const pct = total === 0 ? 1 : Math.max(0, Math.min(1, (current - start) / total));
        $('goalStart').textContent = FT.formatKg(start);
        $('goalNow').textContent = FT.formatKg(current);
        $('goalTarget').textContent = FT.formatKg(goal);
        $('goalBar').style.width = pct * 100 + '%';
        $('goalPct').textContent = Math.round(pct * 100) + '%';

        // ---------- KPI kártyák ----------
        $('kpiWeight').textContent = FT.formatKg(current);
        $('kpiWeightSub').textContent = weights.length ? 'Utolsó mérés: ' + FT.formatDate(weights[weights.length - 1].date) : '';

        const left = Math.abs(goal - current);
        $('kpiLeft').textContent = FT.formatKg(left);
        $('kpiLeftSub').textContent = left < 0.1 ? 'Cél elérve! 🎉' : 'Célsúly: ' + FT.formatKg(goal);

        const bmi = current / Math.pow(profile.height / 100, 2);
        $('kpiBmi').textContent = bmi.toFixed(1).replace('.', ',');
        $('kpiBmiSub').textContent = bmi < 18.5 ? 'Sovány' : bmi < 25 ? 'Normál testsúly' : bmi < 30 ? 'Túlsúly' : 'Elhízás';

        const month = FT.todayISO().slice(0, 7);
        $('kpiWorkouts').textContent = completed.length;
        $('kpiWorkoutsSub').textContent = 'Ebben a hónapban: ' + completed.filter((w) => w.date.startsWith(month)).length;

        renderChart(weights, goal);
        renderWeightList(weights);
        renderWeeks(completed, profile.weeklyTarget || 3);
        renderRecords(completed);
    }

    // ---------- Testsúly grafikon (SVG) ----------
    function renderChart(weights, goal) {
        const holder = $('weightChart');
        if (weights.length < 2) {
            holder.innerHTML = '<div class="ft-empty h-100 d-flex align-items-center justify-content-center">Legalább két mérés kell a grafikonhoz. Rögzítsd a testsúlyodat a jobb oldalon!</div>';
            return;
        }
        const W = Math.max(300, Math.round(holder.clientWidth || 640)), H = 240, padL = 44, padR = 16, padT = 16, padB = 28;
        const values = weights.map((w) => w.kg).concat(goal);
        const min = Math.floor(Math.min(...values) - 1);
        const max = Math.ceil(Math.max(...values) + 1);
        const x = (i) => padL + (i / (weights.length - 1)) * (W - padL - padR);
        const y = (kg) => padT + ((max - kg) / (max - min)) * (H - padT - padB);

        const line = weights.map((w, i) => (i ? 'L' : 'M') + x(i).toFixed(1) + ' ' + y(w.kg).toFixed(1)).join(' ');
        const area = line + ` L${x(weights.length - 1).toFixed(1)} ${H - padB} L${padL} ${H - padB} Z`;
        const dots = weights.map((w, i) => `<circle cx="${x(i).toFixed(1)}" cy="${y(w.kg).toFixed(1)}" r="4" fill="#0F172A" stroke="#00B894" stroke-width="2"><title>${FT.formatDate(w.date)}: ${FT.formatKg(w.kg)}</title></circle>`).join('');
        const labelIdx = [...new Set([0, Math.floor((weights.length - 1) / 2), weights.length - 1])];
        const xLabels = labelIdx.map((i) => `<text x="${x(i)}" y="${H - 6}" text-anchor="${i === 0 ? 'start' : i === weights.length - 1 ? 'end' : 'middle'}" fill="#94A3B8" font-size="12">${FT.formatDate(weights[i].date, { month: 'short', day: 'numeric' })}</text>`).join('');

        holder.innerHTML = `
            <svg viewBox="0 0 ${W} ${H}" role="img" aria-label="Testsúly grafikon">
                <defs>
                    <linearGradient id="wLine" x1="0" x2="1"><stop offset="0" stop-color="#6C5CE7"/><stop offset="1" stop-color="#00B894"/></linearGradient>
                    <linearGradient id="wArea" x1="0" x2="0" y1="0" y2="1"><stop offset="0" stop-color="#6C5CE7" stop-opacity=".3"/><stop offset="1" stop-color="#6C5CE7" stop-opacity="0"/></linearGradient>
                </defs>
                <text x="0" y="${y(max) + 4}" fill="#94A3B8" font-size="12">${max} kg</text>
                <text x="0" y="${y(min) + 4}" fill="#94A3B8" font-size="12">${min} kg</text>
                <line x1="${padL}" x2="${W - padR}" y1="${y(goal)}" y2="${y(goal)}" stroke="#00B894" stroke-dasharray="6 6" stroke-width="1.5" opacity=".8"/>
                <text x="${W - padR}" y="${y(goal) - 6}" text-anchor="end" fill="#00B894" font-size="12" font-weight="600">Cél: ${FT.formatKg(goal)}</text>
                <path d="${area}" fill="url(#wArea)"/>
                <path d="${line}" fill="none" stroke="url(#wLine)" stroke-width="3" stroke-linejoin="round" stroke-linecap="round"/>
                ${dots}
                ${xLabels}
            </svg>`;
    }

    function renderWeightList(weights) {
        const holder = $('weightList');
        if (weights.length === 0) {
            holder.innerHTML = '<p class="text-body-secondary small mb-0">Még nincs mérés.</p>';
            return;
        }
        holder.innerHTML = weights.slice().reverse().slice(0, 6).map((w, i, arr) => {
            const prev = arr[i + 1];
            const diff = prev ? Math.round((w.kg - prev.kg) * 10) / 10 : null;
            const diffText = diff === null || diff === 0 ? '' :
                `<span class="small ${diff < 0 ? 'text-success' : 'text-body-secondary'}">${diff > 0 ? '+' : '−'}${FT.formatKg(Math.abs(diff))}</span>`;
            return `
                <div class="ft-entry">
                    <span class="text-body-secondary">${FT.formatDate(w.date)}</span>
                    <span class="d-flex align-items-center gap-2">${diffText}<b>${FT.formatKg(w.kg)}</b>
                        <button class="ft-remove" type="button" data-del-weight="${w.date}" aria-label="Mérés törlése">✕</button></span>
                </div>`;
        }).join('');
    }

    // ---------- Heti edzések (utolsó 8 hét) ----------
    function renderWeeks(completed, target) {
        const rows = [];
        for (let i = 7; i >= 0; i--) {
            const startDate = new Date(FT.weekStart());
            startDate.setDate(startDate.getDate() - i * 7);
            const from = startDate.toLocaleDateString('sv-SE');
            const toDate = new Date(startDate);
            toDate.setDate(toDate.getDate() + 7);
            const to = toDate.toLocaleDateString('sv-SE');
            const count = completed.filter((w) => w.date >= from && w.date < to).length;
            rows.push(`
                <div class="ft-week-row">
                    <span class="text-body-secondary">${startDate.toLocaleDateString('hu-HU', { month: 'short', day: 'numeric' })}</span>
                    <div class="progress ft-bar" role="progressbar" aria-label="${count} edzés"><div class="progress-bar ft-gradient" style="width:${Math.min(count / target, 1) * 100}%"></div></div>
                    <b class="text-end">${count}</b>
                </div>`);
        }
        $('weekBars').innerHTML = rows.join('');
        $('totalVolume').textContent = FT.formatKg(completed.reduce((sum, w) => sum + (w.volume || 0), 0));
    }

    // ---------- Legjobb eredmények ----------
    function renderRecords(completed) {
        const map = {};
        completed.forEach((w) => w.exercises.forEach((ex) => {
            const best = Math.max(...ex.sets.map((s) => Number(s.kg) || 0));
            const r = map[ex.name] || (map[ex.name] = { max: 0, count: 0, last: '' });
            r.max = Math.max(r.max, best);
            r.count += 1;
            if (w.date > r.last) r.last = w.date;
        }));
        const list = Object.entries(map).sort((a, b) => b[1].max - a[1].max);
        $('recordRows').innerHTML = list.length === 0
            ? '<tr><td colspan="4" class="text-body-secondary">Az elvégzett edzéseid után itt jelennek meg a rekordjaid.</td></tr>'
            : list.slice(0, 8).map(([name, r]) => `
                <tr>
                    <td>${FT.esc(name)}</td>
                    <td class="text-success fw-semibold">${r.max > 0 ? FT.formatKg(r.max) : '–'}</td>
                    <td>${r.count}×</td>
                    <td>${FT.formatDate(r.last)}</td>
                </tr>`).join('');
    }

    // ---------- Események ----------
    $('weightForm').addEventListener('submit', (event) => {
        event.preventDefault();
        const kg = Number($('wKg').value);
        FT.addWeight(dateInput.value, kg);
        const profile = FT.getProfile();
        const latest = FT.getWeights().slice(-1)[0];
        profile.weight = latest.kg;
        FT.saveProfile(profile);
        $('wKg').value = '';
        render();
        showToast('Testsúly elmentve.');
    });

    $('weightList').addEventListener('click', (event) => {
        const button = event.target.closest('[data-del-weight]');
        if (!button) return;
        FT.saveWeights(FT.getWeights().filter((w) => w.date !== button.dataset.delWeight));
        render();
    });

    render();

    // A grafikon átméretezéskor újrarajzolódik, hogy a feliratok ne torzuljanak
    let resizeTimer;
    window.addEventListener('resize', () => {
        clearTimeout(resizeTimer);
        resizeTimer = setTimeout(() => renderChart(FT.getWeights(), FT.getProfile().goalWeight), 150);
    });
});
