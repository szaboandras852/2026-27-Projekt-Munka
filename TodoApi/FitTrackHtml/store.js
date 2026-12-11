// =========================================================
// FitTrack – adattárolás és bejelentkezési állapot
//
// A backendnek jelenleg csak regisztrációs és bejelentkezési
// végpontja van, ezért a fiókhoz tartozó adatokat (profil,
// edzések, testsúly) a böngésző localStorage-ában tároljuk,
// e-mail címenként külön. Ha később lesz rá API, csak ezt a
// fájlt kell átírni.
// =========================================================

const FT = (() => {
    const read = (key, fallback) => {
        try {
            const value = localStorage.getItem(key);
            return value ? JSON.parse(value) : fallback;
        } catch {
            return fallback;
        }
    };
    const write = (key, value) => localStorage.setItem(key, JSON.stringify(value));

    const session = () => read('ft_session', null);
    const userKey = (name) => {
        const s = session();
        return s ? 'ft_user_' + s.email.toLowerCase() + '_' + name : null;
    };

    // ---------- Gyakorlattár ----------
    const EXERCISES = [
        { name: 'Fekvenyomás rúddal', muscle: 'Mell', desc: 'Mell • alapgyakorlat' },
        { name: 'Ferdepados kézisúlyzós nyomás', muscle: 'Mell', desc: 'Mell • felső mellizom' },
        { name: 'Tárogatás kábelen', muscle: 'Mell', desc: 'Mell • izolációs' },
        { name: 'Lehúzás mellhez', muscle: 'Hát', desc: 'Hát • széles hátizom' },
        { name: 'Evezés rúddal', muscle: 'Hát', desc: 'Hát • hátvastagság' },
        { name: 'Felhúzás', muscle: 'Hát', desc: 'Hát • alapgyakorlat' },
        { name: 'Guggolás', muscle: 'Láb', desc: 'Láb • alapgyakorlat' },
        { name: 'Lábtoló', muscle: 'Láb', desc: 'Láb • comb és farizom' },
        { name: 'Kitörés kézisúlyzóval', muscle: 'Láb', desc: 'Láb • egyoldalas' },
        { name: 'Vállból nyomás', muscle: 'Váll', desc: 'Váll • alapgyakorlat' },
        { name: 'Oldalemelés', muscle: 'Váll', desc: 'Váll • oldalsó delta' },
        { name: 'Bicepsz állva rúddal', muscle: 'Kar', desc: 'Kar • bicepsz' },
        { name: 'Tricepsz letolás', muscle: 'Kar', desc: 'Kar • tricepsz' },
        { name: 'Plank', muscle: 'Has', desc: 'Has • törzsstabilitás' },
        { name: 'Hasprés', muscle: 'Has', desc: 'Has • egyenes hasizom' },
        { name: 'Futás (futópad)', muscle: 'Kardió', desc: 'Kardió • állóképesség' },
    ];

    // ---------- Közösségi tér: induló bejegyzések ----------
    const SEED_POSTS = [
        {
            id: 'seed-1', author: 'FitTrack csapat', initials: 'FT', tag: 'Kihívás',
            text: 'Heti kihívás: teljesíts 3 edzést 7 nap alatt! Pipáld ki az edzéseidet, és oszd meg itt, ha megvan. 💪',
            createdAt: '2026-12-07T08:00:00', likes: []
        },
        {
            id: 'seed-2', author: 'FitTrack csapat', initials: 'FT', tag: 'Tipp',
            text: 'Tipp: a testsúlyodat mindig ugyanabban a napszakban mérd – például reggel, ébredés után. Így sokkal pontosabb lesz a statisztikád.',
            createdAt: '2026-12-05T09:30:00', likes: []
        },
    ];

    const todayISO = () => new Date().toLocaleDateString('sv-SE');

    return {
        EXERCISES,
        todayISO,
        uid: () => Date.now().toString(36) + Math.random().toString(36).slice(2, 7),

        // ---------- Munkamenet ----------
        session,
        login(email) {
            const users = read('ft_users', {});
            const known = users[email.toLowerCase()];
            write('ft_session', { email, username: known ? known.username : email.split('@')[0] });
        },
        logout() {
            localStorage.removeItem('ft_session');
        },
        rememberUser(email, username) {
            const users = read('ft_users', {});
            users[email.toLowerCase()] = { username };
            write('ft_users', users);
        },

        /**
         * Oldalvédelem. Kijelentkezve a bejelentkezésre visz,
         * profil nélkül (ha kell) az adatlapra.
         */
        guard({ profile = true } = {}) {
            if (!session()) {
                location.replace('login.html');
                return false;
            }
            if (profile && !this.getProfile()) {
                location.replace('adatok.html');
                return false;
            }
            return true;
        },

        // ---------- Profil ----------
        getProfile: () => read(userKey('profile'), null),
        saveProfile: (profile) => write(userKey('profile'), profile),
        displayName() {
            const p = this.getProfile();
            const s = session();
            return (p && p.name) || (s && s.username) || '';
        },
        initials() {
            const name = this.displayName().trim();
            if (!name) return '?';
            const parts = name.split(/\s+/);
            return (parts[0][0] + (parts[1] ? parts[1][0] : '')).toUpperCase();
        },

        // ---------- Edzések ----------
        getPlanned: () => read(userKey('planned'), []),
        savePlanned: (list) => write(userKey('planned'), list),
        getCompleted: () => read(userKey('completed'), []),
        saveCompleted: (list) => write(userKey('completed'), list),

        // ---------- Testsúly ----------
        getWeights: () => read(userKey('weights'), []),
        saveWeights(list) {
            list.sort((a, b) => a.date.localeCompare(b.date));
            write(userKey('weights'), list);
        },
        addWeight(date, kg) {
            const list = this.getWeights().filter((w) => w.date !== date);
            list.push({ date, kg });
            this.saveWeights(list);
        },

        // ---------- Közösségi tér ----------
        getPosts: () => read('ft_posts', SEED_POSTS),
        savePosts: (list) => write('ft_posts', list),
        addPost(text, tag = 'Bejegyzés') {
            const posts = this.getPosts();
            posts.unshift({
                id: this.uid(), author: this.displayName(), initials: this.initials(),
                email: session().email, tag, text, createdAt: new Date().toISOString(), likes: []
            });
            this.savePosts(posts);
        },

        // ---------- Segédfüggvények ----------
        esc(text) {
            const div = document.createElement('div');
            div.textContent = text == null ? '' : String(text);
            return div.innerHTML;
        },
        formatDate(iso, options = { month: 'short', day: 'numeric', weekday: 'short' }) {
            if (!iso) return '';
            return new Date(iso.length === 10 ? iso + 'T00:00' : iso).toLocaleDateString('hu-HU', options);
        },
        relativeDay(iso) {
            const today = todayISO();
            const tomorrow = new Date(Date.now() + 864e5).toLocaleDateString('sv-SE');
            if (iso === today) return 'Ma';
            if (iso === tomorrow) return 'Holnap';
            return this.formatDate(iso);
        },
        timeAgo(iso) {
            const diff = (Date.now() - new Date(iso).getTime()) / 1000;
            if (diff < 60) return 'épp most';
            if (diff < 3600) return Math.floor(diff / 60) + ' perce';
            if (diff < 86400) return Math.floor(diff / 3600) + ' órája';
            if (diff < 7 * 86400) return Math.floor(diff / 86400) + ' napja';
            return this.formatDate(iso, { year: 'numeric', month: 'short', day: 'numeric' });
        },
        /** Hétfővel kezdődő hét első napja (YYYY-MM-DD) */
        weekStart(date = new Date()) {
            const d = new Date(date);
            d.setHours(0, 0, 0, 0);
            d.setDate(d.getDate() - ((d.getDay() + 6) % 7));
            return d.toLocaleDateString('sv-SE');
        },
        workoutVolume(workout) {
            return workout.exercises.reduce((sum, ex) =>
                sum + ex.sets.reduce((s, set) => s + (Number(set.kg) || 0) * (Number(set.reps) || 0), 0), 0);
        },
        formatKg(kg) {
            return (Math.round(kg * 10) / 10).toLocaleString('hu-HU') + ' kg';
        },
    };
})();
