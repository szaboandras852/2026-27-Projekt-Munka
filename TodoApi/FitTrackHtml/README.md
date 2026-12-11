# FitTrack – 3. verzió (Bootstrap 5)

Minden oldal két CSS-fájlt tölt be: a közös `css/common.css`-t és a saját oldal-CSS-ét.

## Oldalak és folyamat

```
index.html (kezdőlap, közösségi tér)
   │  kijelentkezve innen csak a bejelentkezés érhető el
   ▼
login.html (bejelentkezés / regisztráció)
   │  első bejelentkezés                 későbbi bejelentkezés
   ▼                                          │
adatok.html (nem, súly, célsúly, cél…)        │
   │                                          │
   └──────────────► index.html ◄──────────────┘
                    (bejelentkezve: teljes menü)
                       ├─ tervezo.html      Edzés tervezése
                       ├─ edzeseim.html     Tervezett edzések kipipálása → Elvégzett
                       └─ statisztikak.html Fogyás, célhoz mért haladás, rekordok
```

- A védett oldalak (tervező, edzéseim, statisztikák) kijelentkezve a bejelentkezésre irányítanak.
- Ha nincs még kitöltve az adatlap, az adatlapra irányítanak.
- Az adatokat később a fejlécben a monogramra kattintva, az **Adataim** menüpontban lehet módosítani.

## Fájlok

| Fájl                | Tartalom                                                     |
|---------------------|--------------------------------------------------------------|
| `index.html`        | Kezdőlap: szlogen, funkciók, lépések, közösségi tér, felhívás |
| `login.html`        | Bejelentkezés és regisztráció                                |
| `adatok.html`       | Adatlap (első belépéskor), később „Adataim”                  |
| `tervezo.html`      | Edzés tervezése a gyakorlattárból                            |
| `edzeseim.html`     | Tervezett és elvégzett edzések                               |
| `statisztikak.html` | Testsúly, fogyás, BMI, heti edzések, rekordok                |
| `css/common.css`    | Közös stílus: színek, Bootstrap felülírások, fejléc, kártyák |
| `css/index.css`     | A kezdőlap stílusa                                           |
| `css/login.css`     | A bejelentkezés stílusa                                      |
| `css/adatok.css`    | Az adatlap stílusa                                           |
| `css/tervezo.css`   | Az edzéstervező stílusa                                      |
| `css/edzeseim.css`  | Az Edzéseim oldal stílusa                                    |
| `css/statisztikak.css` | A statisztikák stílusa                                    |
| `store.js`          | Adattárolás és bejelentkezési állapot                        |
| `layout.js`         | Közös fejléc (név, kijelentkezés), értesítések               |
| `auth.js`           | Bejelentkezés, regisztráció (API-hívások)                    |
| `home.js`, `onboarding.js`, `planner.js`, `workouts.js`, `stats.js` | Az egyes oldalak működése |

## API

| Funkció       | Útvonal                      | Metódus | Törzs (JSON)                    |
|---------------|------------------------------|---------|---------------------------------|
| Regisztráció  | `/api/gym/RegisterUser`      | POST    | `{ username, password, email }` |
| Bejelentkezés | `/api/gym/AuthenticateLogin` | POST    | `{ email, password }`           |

Az oldalt a backend szerverén keresztül kell megnyitni (nem dupla kattintással), különben az API-hívások nem érik el a szervert.

## Adattárolás

A backendnek jelenleg csak regisztrációs és bejelentkezési végpontja van.
A profil, az edzések, a testsúlymérések és a közösségi bejegyzések ezért a böngésző
`localStorage`-ában tárolódnak, e-mail címenként külön.
Ez azt jelenti, hogy egy másik gépen vagy böngészőben ezek az adatok nem látszanak.
Ha a backendre kerülnek új végpontok (pl. profil mentése, edzések), csak a `store.js`-t kell átírni.
