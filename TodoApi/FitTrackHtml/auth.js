// FitTrack – bejelentkezés és regisztráció

// Közös POST kérés az API felé (JSON törzzsel)
async function postJson(path, data) {
    // Demó változatban nincs backend: minden kérés sikeres
    if (window.FT_DEMO) {
        await new Promise((resolve) => setTimeout(resolve, 300));
        return 'OK';
    }

    const response = await fetch(path, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });

    // A válasz lehet JSON vagy sima szöveg is
    const text = await response.text();
    let body;
    try { body = JSON.parse(text); } catch { body = text; }

    if (!response.ok) {
        throw new Error('Hiba: ' + response.status);
    }
    return body;
}

// Bejelentkezés: POST /api/gym/AuthenticateLogin  { email, password }
async function handleLogin(event) {
    event.preventDefault();
    const button = event.target.querySelector('button[type="submit"]');
    button.disabled = true;

    try {
        const email = document.getElementById('login-email').value;
        await postJson('/api/gym/AuthenticateLogin', {
            email: email,
            password: document.getElementById('login-password').value
        });

        // Első bejelentkezéskor az adatlapra, később a kezdőlapra
        FT.login(email);
        window.location.href = FT.getProfile() ? 'index.html' : 'adatok.html';
    } catch (error) {
        alert('Sikertelen bejelentkezés');
    } finally {
        button.disabled = false;
    }
}

// Regisztráció: POST /api/gym/RegisterUser  { username, password, email }
async function handleRegister(event) {
    event.preventDefault();
    const form = event.target;
    const button = form.querySelector('button[type="submit"]');
    const inputs = form.querySelectorAll('.form-control');
    button.disabled = true;

    const username = document.getElementById('reg-name').value;
    const email = document.getElementById('reg-email').value;

    try {
        await postJson('/api/gym/RegisterUser', {
            username: username,
            password: document.getElementById('reg-password').value,
            email: email
        });

        FT.rememberUser(email, username);

        // Zöld pipák a mezők jobb oldalán (Bootstrap "is-valid")
        inputs.forEach((input) => input.classList.add('is-valid'));
        await new Promise((resolve) => setTimeout(resolve, 300));
        alert('Sikeres regisztráció! Üdvözlünk, ' + username + '! Most jelentkezz be.');
        inputs.forEach((input) => input.classList.remove('is-valid'));

        form.reset();
        bootstrap.Tab.getOrCreateInstance(document.getElementById('login-tab')).show();
        document.getElementById('login-email').value = email;
    } catch (error) {
        inputs.forEach((input) => input.classList.remove('is-valid'));
        alert('Sikertelen regisztráció');
    } finally {
        button.disabled = false;
    }
}

document.getElementById('loginForm').addEventListener('submit', handleLogin);
document.getElementById('registerForm').addEventListener('submit', handleRegister);

// A kezdőlap "Csatlakozom" gombjai a regisztráció fület nyitják meg
if (location.hash === '#register') {
    bootstrap.Tab.getOrCreateInstance(document.getElementById('register-tab')).show();
}
