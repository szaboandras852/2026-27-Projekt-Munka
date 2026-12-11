// FitTrack – kezdőlap: közösségi tér, heti kihívás, előnézet

document.addEventListener('DOMContentLoaded', () => {
    const loggedIn = !!FT.session();
    const feed = document.getElementById('feed');

    // ---------- Közösségi fal ----------
    function renderFeed() {
        const me = loggedIn ? FT.session().email : null;
        const posts = FT.getPosts();
        feed.innerHTML = posts.map((post) => {
            const liked = me && post.likes.includes(me);
            const isBrand = post.author === 'FitTrack csapat';
            return `
                <article class="ft-post">
                    <div class="d-flex align-items-center gap-3">
                        <span class="ft-post-avatar ${isBrand ? 'brand' : ''}">${FT.esc(post.initials)}</span>
                        <div class="flex-grow-1">
                            <div class="ft-post-author">${FT.esc(post.author)}</div>
                            <div class="ft-post-meta">${FT.timeAgo(post.createdAt)}</div>
                        </div>
                        <span class="badge rounded-pill ft-tag">${FT.esc(post.tag)}</span>
                    </div>
                    <p class="ft-post-text">${FT.esc(post.text)}</p>
                    <button class="ft-like ${liked ? 'liked' : ''}" type="button" data-like="${post.id}">
                        ♥ ${post.likes.length > 0 ? post.likes.length : ''} Szurkolok
                    </button>
                </article>`;
        }).join('');
    }

    feed.addEventListener('click', (event) => {
        const button = event.target.closest('[data-like]');
        if (!button) return;
        if (!loggedIn) {
            location.href = 'login.html';
            return;
        }
        const me = FT.session().email;
        const posts = FT.getPosts();
        const post = posts.find((p) => p.id === button.dataset.like);
        post.likes = post.likes.includes(me) ? post.likes.filter((e) => e !== me) : [...post.likes, me];
        FT.savePosts(posts);
        renderFeed();
    });

    document.getElementById('postForm').addEventListener('submit', (event) => {
        event.preventDefault();
        const textarea = document.getElementById('postText');
        const text = textarea.value.trim();
        if (!text) return;
        FT.addPost(text);
        textarea.value = '';
        renderFeed();
        showToast('Bejegyzés közzétéve!');
    });

    renderFeed();

    if (!loggedIn) return;

    // ---------- Heti kihívás és előnézet (saját adatokból) ----------
    const profile = FT.getProfile();
    const completed = FT.getCompleted();
    const weekStart = FT.weekStart();
    const thisWeek = completed.filter((w) => w.date >= weekStart).length;

    document.getElementById('challengeText').textContent = Math.min(thisWeek, 3) + ' / 3';
    document.getElementById('challengeBar').style.width = Math.min(thisWeek / 3, 1) * 100 + '%';

    if (profile) {
        const target = profile.weeklyTarget || 3;
        document.getElementById('previewWeek').textContent = thisWeek + ' / ' + target + ' edzés';
        document.getElementById('previewWeekBar').style.width = Math.min(thisWeek / target, 1) * 100 + '%';

        const weights = FT.getWeights();
        if (weights.length > 0) {
            const change = weights[weights.length - 1].kg - (profile.startWeight || weights[0].kg);
            const sign = change > 0 ? '+' : change < 0 ? '−' : '';
            document.getElementById('previewChange').textContent = sign + FT.formatKg(Math.abs(change));
            document.getElementById('previewSub').textContent = 'a kezdés óta';
            document.getElementById('previewChip').textContent = 'Saját adat';
        }
    }
});
