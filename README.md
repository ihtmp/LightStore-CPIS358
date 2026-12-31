# Light Store — CPIS-358 Final Project

A gaming hardware online store built with **HTML, CSS and JavaScript** (Assignments 1–2) and completed with an **ASP.NET Core 8** server layer using **Razor Pages, Entity Framework Core and SQLite** (Assignment 3): forms with server-side validation, full database CRUD, cookies, sessions and logout.

| | |
|---|---|
| **Course** | CPIS-358 — Internet Applications & Web Programming |
| **Term** | Fall 2026 |
| **Student** | Ayman Ibrahim Alhindi |
| **Student ID** | 2339267 |
| **Section** | IS1 |
| **Work type** | Individual project |
| **Final repository** | https://github.com/ihtmp/LightStore-CPIS358 |

---

## 1. Run the website (about 30 seconds)

**Requirement:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows, macOS or Linux.

```bash
git clone https://github.com/ihtmp/LightStore-CPIS358.git
cd LightStore-CPIS358
dotnet run
```

Then open **http://localhost:8130** in the browser.

- On Windows you can also double-click / run `.\run.ps1` (it finds the .NET SDK even if it is only installed in `%USERPROFILE%\.dotnet`).
- On the first run the app creates `lightstore.db` automatically and seeds it with **9 products**, **1 admin account** and **1 demo customer account**. The database file always stays **next to the project** (`ContentRootPath`), even if you start the app from another folder, so every account you create (and every change to it) is kept after restarts. Delete `lightstore.db` only if you really want a clean database again.
- The app listens on **all network adapters** on port 8130 (`http://*:8130` in `appsettings.json`; a `PORT` environment variable overrides it when hosted).

### Open the site on a phone (same Wi-Fi)

1. Keep the PC and the phone on the **same Wi-Fi / hotspot**.
2. On the PC run `ipconfig` and note the IPv4 address of the active adapter (for example `192.168.3.4`).
3. On the phone open **`http://<PC-IP>:8130`** (for example `http://192.168.3.4:8130`). `localhost` on the phone means the phone itself, so the PC's IP address must be used.
4. Allow the app through Windows Defender Firewall the first time (tick **Private networks** and **Public networks** → *Allow access*), or run once in an **Administrator** PowerShell:

   ```powershell
   New-NetFirewallRule -DisplayName "LightStore CPIS-358 (TCP 8130, local network)" -Direction Inbound -Action Allow -Protocol TCP -LocalPort 8130 -Profile Any -RemoteAddress LocalSubnet
   ```

The header is rendered by the server on every page, so the same session and the **Keep me signed in** cookie work identically on the phone. On small screens the account links (**My account**, **Log out** / **Log in**, **Sign up**) are inside the ☰ menu.

### Put the site online (free, link named `lightstore`)

`render.yaml` in this repository is a free **Render Blueprint** named **`lightstore`**, so the same app can be published at **`https://lightstore.onrender.com`** — reachable from anywhere, without keeping this PC on:

1. Open <https://render.com/deploy?repo=https://github.com/ihtmp/LightStore-CPIS358> and sign in with GitHub (authorise access to `ihtmp/LightStore-CPIS358` if asked).
2. Keep the blueprint values (service name `lightstore`, **Free** plan) and click **Apply** / **Deploy**.
3. After the first Docker build (2–3 minutes) the site is live at `https://lightstore.onrender.com`.

- The Render free plan sleeps after 15 minutes without visitors; the next visit wakes it in about 30–60 seconds.
- Inside a hosted container the SQLite database is recreated on every deploy / restart: the 9 seeded products, the single admin account and the demo customer come back automatically (accounts created on the live site are not permanent).

**Accounts**

| Role | Email | Password | What it can do |
|---|---|---|---|
| Demo customer | `demo@lightstore.sa` | `Light1234` | Shop, sign in, view `/account`, log out — **no** access to `/admin/products` |

The **admin account** is the only one that can open `/admin/products` and add, edit or delete products (`Users.IsAdmin = 1`, seeded from `DbSeeder.AdminEmail`). Its credentials are private and are **not** published in this README. Any new sign-up from `/signup.html` is a normal customer account.

---

## 2. Pages

| Page | URL | What it shows |
|---|---|---|
| Home | `/` or `/index.html` | Razor Page (`Pages/Home.cshtml`) — store front, banner image map, product highlights, live session badge in the header |
| Shop | `/products.html` | Razor Page (`Pages/Shop.cshtml`) — product catalogue, search, category filters, sorting and JavaScript cart |
| About us + contact form | `/about.html` | Razor Page — validates and **INSERTs** the message into the `Messages` table |
| Log in | `/login.html` | Razor Page — checks the hashed password, starts a **session**, sets the remember-me **cookie** (`light_user`, 30 days — *Keep me signed in* is ticked by default) and pre-fills the email next time from `light_last_email` |
| Sign up | `/signup.html` | Razor Page — validates, hashes the password, **INSERTs** a row into `Users`, signs the new customer in and sets the same 30-day `light_user` cookie |
| My account | `/account` | **Account settings** (signed-in users only): **Edit account details** (full name, email, phone, city → `UPDATE Users`), **Change password** (current password checked, new PBKDF2 hash saved); plus live session values, every cookie the browser sends, theme cookie switch, database counters, logout button |
| Products admin | `/admin/products` | **Admin account only** (the single `Users.IsAdmin = 1` account): **CRUD** on the `Products` table — list/read, search, insert, update (Edit), delete. Guests are redirected to login; customer accounts are redirected to `/account` with an “Access denied” message |
| Log out | `/logout` | Clears the session and deletes the `light_user` cookie (the login box keeps the last email only) |
| Session status API | `/api/status` | JSON used by the header badge on every page (logged in / guest, visits, session id) |

Every page shares the same header navigation (Home · Shop · About us · My account) and footer, and every page gets a live **“session active / guest session”** badge from `/api/status`.

- **Guest header:** Log in + Sign up.
- **Signed-in header:** the Log in and Sign up buttons are replaced by **Hi, first name** (→ `/account`) and **Log out**. Every page (Home, Shop, About us, Log in, Sign up, My account, Admin) is a Razor Page, so the **server renders the header from the live session** and the buttons never flip back to “Log in” while you move between pages (HTML is sent with `Cache-Control: no-store`, so the back button cannot show a stale guest header either). `js/main.js` only refreshes the header + session badge from `/api/status` and re-renders it when the browser restores a page from its back/forward cache.
- **Phone layout:** on small screens the header buttons are hidden and the ☰ menu ends with **My account (Hi, name)** + **Log out** (or **Log in** + **Sign up** for guests).
- The **Admin** link and the **Open admin (CRUD)** button appear only for the admin account.
- Clicking Home / Shop / About us / My account keeps you signed in on every page; closing and reopening the browser keeps you signed in too (30-day `light_user` cookie).

### Roles — one admin account only

- The single **admin** is the account with `Users.IsAdmin = 1` (`DbSeeder.AdminEmail`), seeded automatically on first run (`DbSeeder.EnsureAdmin`). Its credentials are kept private and are not printed in this README (the admin email and password live in `Data/DbSeeder.cs` and in the demo walkthrough).
- Every account created from `/signup.html` is a normal **customer** (`IsAdmin = 0`) — it can shop, sign in, see `/account` and log out, but cannot open `/admin/products` or run any create/update/delete handler (the server redirects it back to `/account` with “Access denied …”, even if it types the URL or posts the form directly). The seeded `demo@lightstore.sa` account is a customer too.
- Guests (not signed in) are redirected to `/login.html` from `/admin/products`.
- Existing `lightstore.db` files are upgraded automatically on startup: the `IsAdmin` column is added if missing (`DbSeeder.UpgradeSchema`) and the admin role is always given to the `DbSeeder.AdminEmail` account only (`DbSeeder.EnsureAdmin` — the account is created with the default password if it does not exist yet, and any other account is demoted to customer).

---

## 3. What the project covers (instructor review checklist)

| Requirement | Where to see it |
|---|---|
| **Navigation** | Shared header/footer on all pages; banner image map links to About us and Shop; login/sign-up/account links work from every page (Admin link shows only for the admin account). |
| **Validation** | *Client side (JavaScript):* `js/main.js` validates login, sign-up (`#signupForm`), contact (`#contactForm`) and the account forms (`#profileForm`, `#passwordForm`) before posting — required fields, email format, Saudi mobile format, password strength, password confirmation, terms. *Server side (ASP.NET):* re-validated in `Signup.cshtml.cs`, `Login.cshtml.cs`, `About.cshtml.cs` and `Account.cshtml.cs`; errors are shown with typed values kept. |
| **Login** | `/login.html` checks the email + PBKDF2-SHA256 hash against the `Users` table, writes the user into the session, sets the 30-day `light_user` cookie (*Keep me signed in*, ticked by default — untick it for a session-only login), then redirects to `/account`. Wrong credentials are rejected. |
| **Database — add** | Sign-up inserts a `Users` row; the contact form inserts a `Messages` row; `/admin/products` → **Insert a product** inserts a `Products` row (message: `INSERT: added ...`). |
| **Database — retrieve / search** | `/admin/products` lists every product; the search box filters by name or category using a real SQL query (`WHERE ... LIKE`). `/account` shows row counts of all three tables. |
| **Database — edit** | `/admin/products` → **Edit** loads the row into the update form → **UPDATE row** saves it (message: `UPDATE: saved changes ...`). `/account` → **Edit account details** updates the signed-in user's own `Users` row (name, email, phone, city — unique email checked, session + remember-me cookie kept in sync; the admin's email is locked because it is what identifies the single admin account), and **Change password** verifies the current password and saves a new PBKDF2-SHA256 hash. |
| **Database — delete** | `/admin/products` → **Delete** (with confirmation prompt) removes the row (message: `DELETE: removed product ...`). |
| **Sessions** | Stores `UserId`, `UserName`, `UserEmail`, `IsAdmin` after login/sign-up, a `Visits` page-view counter and the session id (`.LightStore.Session`, 8-hour idle timeout). The session is kept while you browse every page; if the browser is closed, the middleware rebuilds it from the `light_user` cookie. `/admin/products` and all its create/update/delete handlers require an admin session: guests are redirected to login, signed-in customers get “Access denied” and are sent to `/account`, and their direct POSTs change nothing. Logout clears the session. |
| **Cookies** | `light_user` (30-day HttpOnly “keep me signed in”, set on login and on sign-up), `light_last_email` (pre-fills the login email box), `light_theme` (light/dark), `light_last_visit` (last account page visit) and `light_last_signup` (last sign-up email). The `/account` page lists every cookie received by the server so it can be checked live. |
| **Logout** | **Log out** in the header (or inside the ☰ menu on a phone) / the **Log out & clear session** button on `/account` (or `GET /logout`) clears the session, deletes `light_user` and returns the site to guest mode. |

---

## 4. Database (SQLite — `lightstore.db`)

Created and seeded automatically by `Data/DbSeeder.cs` on the first run; the file is intentionally **not** committed (see `.gitignore`). It is always created next to the project (`D:\Ai\LightStore-CPIS358\lightstore.db` on this machine), no matter which folder the app is started from, so accounts created in the browser stay in the same database across restarts.

| Table | Columns | Filled by |
|---|---|---|
| `Products` | Id, Name, Category, Price, Description, Badge, ImageUrl, Stock | Seeder (9 rows) + `/admin/products` CRUD |
| `Users` | Id, FullName, Email (unique), Phone, City, PasswordHash, CreatedAt, IsAdmin | Seeder (the single admin account + demo customer) + `/signup.html` (always `IsAdmin = 0`) |
| `Messages` | Id, Name, Email, Body, CreatedAt | `/about.html` contact form |

Passwords are stored only as PBKDF2-SHA256 hashes with a random salt (`Security/PasswordHasher.cs`).

---

## 5. Project structure

```
LightStoreAspNet.csproj      ASP.NET Core 8 web project (EF Core SQLite package)
Program.cs                   services, absolute SQLite path (ContentRootPath/lightstore.db), session + cookie
                             middleware, no-store HTML caching, /api/status
appsettings.json             SQLite connection string + port 8130 on all interfaces (http://*:8130)
run.ps1                      one-click helper to start the site on Windows
Dockerfile                   container build for hosted demos
Data/
  AppDbContext.cs            EF Core DbContext (Products, Users, Messages)
  DbSeeder.cs                first-run seed: 9 products, admin account, demo customer; old-DB upgrade
Models/
  Product.cs, UserAccount.cs, ContactMessage.cs
Security/
  PasswordHasher.cs          PBKDF2-SHA256 hash + verify
Pages/
  StorePageModel.cs          shared header state (LoggedIn, FirstName, IsAdmin) + HomeModel / ShopModel
  Home.cshtml                /  and /index.html   store front (renders the header from the session)
  Shop.cshtml                /products.html       product catalogue + JavaScript cart
  Login.cshtml(.cs)          /login.html   session + remember-me cookie + last-email cookie
  Signup.cshtml(.cs)         /signup.html  server validation + INSERT Users + signs the customer in
  About.cshtml(.cs)          /about.html   contact form + INSERT Messages
  Account.cshtml(.cs)        /account      edit account details + change password, session values, cookie table, theme cookie, logout
  Logout.cshtml(.cs)         /logout       clears session + cookie
  Admin/Products.cshtml(.cs) /admin/products  admin-only full CRUD + search
wwwroot/                     the Assignments 1–2 front end (design unchanged, now rendered by the Razor pages)
  css/styles.css, js/main.js, assets/img/
docs/
  reports/                   completed reports for Assignments 1, 2 and 3
  evidence/                  sitemaps, screenshots and contribution-calendar images
DEMO-VIDEO-SCRIPT.md         1–2 minute walkthrough script for the demo video
```

---

## 6. Screenshots from the running application

| | |
|---|---|
| ![Session and cookies on /account](docs/evidence/assignment3/raw/a3-03-account-session-cookies.png) | ![Products admin CRUD](docs/evidence/assignment3/raw/a3-04-admin-crud.png) |
| **`/account`** — live session values, cookie list and logout button | **`/admin/products`** — list, search, insert, edit and delete in SQLite |
| ![Sign-up validation](docs/evidence/assignment3/raw/a3-02b-signup-server-error.png) | ![Products page with session badge](docs/evidence/assignment3/raw/a3-07-products-session-badge.png) |
| **`/signup.html`** — server-side validation (existing email) | **`/products.html`** — original static shop with the live session badge |

More screenshots (login, contact success, search, sitemap, contribution calendar) are in `docs/evidence/assignment3/`.

---

## 7. Assignment reports and evidence

| Assignment | Report | Evidence |
|---|---|---|
| Assignment 1 — HTML & CSS website | [`docs/reports/Assignment1-Report.docx`](docs/reports/Assignment1-Report.docx) · [PDF](docs/reports/Assignment1-Report.pdf) | [`docs/evidence/assignment1/`](docs/evidence/assignment1/) |
| Assignment 2 — JavaScript & GitHub | [`docs/reports/Assignment2-Report.docx`](docs/reports/Assignment2-Report.docx) | [`docs/evidence/assignment2/`](docs/evidence/assignment2/) |
| Assignment 3 — ASP.NET Core, forms, CRUD, cookies, sessions | [`docs/reports/Assignment3-Report.docx`](docs/reports/Assignment3-Report.docx) | [`docs/evidence/assignment3/`](docs/evidence/assignment3/) |

The Assignment 2 and Assignment 3 repositories are also kept separately:

- Assignment 2 — static website (HTML, CSS, JavaScript): https://github.com/ihtmp/Lightstore_js
- Assignment 3 — ASP.NET Core app: https://github.com/ihtmp/Lightstore_AspNet

Assignment 1 (the HTML/CSS website) is documented in `docs/reports/Assignment1-Report.docx` with its sitemap in `docs/evidence/assignment1/`; its pages are part of the same website code in `wwwroot/`.

This repository (**LightStore-CPIS358**) is the single final repository that combines the complete work: final website code, database layer, reports and evidence.

---

## 8. Demo video

`DEMO-VIDEO-SCRIPT.md` contains the 1–2 minute walkthrough script: navigation → validation → login → database add / retrieve / edit / delete → sessions & cookies → logout.
