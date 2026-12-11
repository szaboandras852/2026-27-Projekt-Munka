// FitTrack – adatlap: első bejelentkezéskor kitöltendő, később "Adataim"

document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('profileForm');
    const weekly = document.getElementById('p-weekly');
    const weeklyValue = document.getElementById('weeklyValue');
    const existing = FT.getProfile();
    const $ = (id) => document.getElementById(id);

    weekly.addEventListener('input', () => { weeklyValue.textContent = weekly.value; });

    if (existing) {
        // Szerkesztés mód: a mentett adatok betöltése
        $('stepChip').textContent = 'Profil';
        $('profileTitle').textContent = 'Adataim';
        $('profileSubtitle').textContent = 'Itt módosíthatod a fiókodhoz mentett adatokat.';
        $('saveBtn').textContent = 'Mentés';
        $('cancelBtn').hidden = false;

        $('p-name').value = existing.name;
        form.querySelector(`input[name="gender"][value="${existing.gender}"]`).checked = true;
        $('p-birth').value = existing.birthYear;
        $('p-height').value = existing.height;
        $('p-weight').value = existing.weight;
        $('p-goal-weight').value = existing.goalWeight;
        form.querySelector(`input[name="goal"][value="${existing.goal}"]`).checked = true;
        $('p-level').value = existing.level;
        $('p-activity').value = existing.activity;
        weekly.value = existing.weeklyTarget;
        weeklyValue.textContent = existing.weeklyTarget;
    } else {
        $('p-name').value = FT.session().username || '';
        $('profileTitle').textContent = 'Üdv a FitTrackben! Mesélj magadról';
    }

    form.addEventListener('submit', (event) => {
        event.preventDefault();
        if (!form.reportValidity()) return;

        const weight = Number($('p-weight').value);
        const profile = {
            name: $('p-name').value.trim(),
            gender: form.querySelector('input[name="gender"]:checked').value,
            birthYear: Number($('p-birth').value),
            height: Number($('p-height').value),
            weight: weight,
            startWeight: existing ? existing.startWeight : weight,
            goalWeight: Number($('p-goal-weight').value),
            goal: form.querySelector('input[name="goal"]:checked').value,
            level: $('p-level').value,
            activity: $('p-activity').value,
            weeklyTarget: Number(weekly.value),
            createdAt: existing ? existing.createdAt : new Date().toISOString(),
        };
        FT.saveProfile(profile);

        // Első kitöltéskor, vagy ha változott a súly, mérésként is elmentjük
        if (!existing || existing.weight !== weight) {
            FT.addWeight(FT.todayISO(), weight);
        }

        location.href = 'index.html';
    });
});
