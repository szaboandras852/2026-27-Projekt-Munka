# FitTrack – Bootstrap 5

A FitTrack weboldal Bootstrap 5.3 keretrendszerrel.
A Bootstrapet CDN-ről tölti be, ezért az oldalak megnyitásához internetkapcsolat kell.

## Fájlok

| Fájl                | Tartalom                                                         |
|---------------------|------------------------------------------------------------------|
| `index.html`        | Kezdőlap                                                         |
| `edzesnaplo.html`   | Edzésnapló (kereséssel, szűréssel)                               |
| `statisztikak.html` | Statisztikák                                                     |
| `gyakorlatok.html`  | Gyakorlatok (kereséssel, szűréssel)                              |
| `login.html`        | Bejelentkezés és regisztráció                                    |
| `fittrack.css`      | Közös téma: a Bootstrap színeinek átállítása + egyedi elemek     |
| `app.js`            | Pipák, új sorozat, edzés mentése, keresés és szűrés              |
| `auth.js`           | Bejelentkezés és regisztráció (API-hívások)                      |
| `logo.png`          | Ikon                                                             |

A korábbi `indexstyle.css`, `edzesnaplostyle.css`, `statisztikakstyle.css`,
`gyakorlatokstyle.css` és `loginstyle.css` helyett egyetlen `fittrack.css` van.

## Használt Bootstrap elemek

- **Navbar**: kis képernyőn összecsukható menü (hamburger gomb)
- **Grid** (`row`, `col-*`): reszponzív elrendezés
- **Card**, **Table**, **Badge**, **Progress**: kártyák, táblázatok, címkék, sávok
- **Form** (`form-control`, `form-select`): beviteli mezők
- **Modal**: „Új edzés indítása” ablak
- **Tab**: Bejelentkezés / Regisztráció fülek
- **Validáció** (`is-valid`): zöld pipa a mezőkben sikeres regisztráció után

## API

| Funkció       | Útvonal                      | Metódus | Törzs (JSON)                    |
|---------------|------------------------------|---------|---------------------------------|
| Regisztráció  | `/api/gym/RegisterUser`      | POST    | `{ username, password, email }` |
| Bejelentkezés | `/api/gym/AuthenticateLogin` | POST    | `{ email, password }`           |

Az oldalt a backend szerverén keresztül kell megnyitni (nem dupla kattintással),
különben az API-hívások nem érik el a szervert.
