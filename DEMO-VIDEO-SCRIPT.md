# Demo video script — 1 to 2 minutes

The instructor asked for **one short video (1–2 minutes maximum)** recorded with a phone / WhatsApp camera on the running website, explaining each feature briefly. No slides and no new code are needed.

## Before you press record

1. Open **PowerShell** in the project folder (`D:\Ai\LightStore-CPIS358`) and run:
   ```powershell
   .\run.ps1
   ```
   Wait for `Now listening on: http://localhost:8130`.
   *(If you want a clean database for the video, delete `lightstore.db` first — the app recreates it with 9 products and the demo account.)*
2. Open **Edge or Chrome** → `http://localhost:8130` → press **F11** (full screen) and zoom to ~100 % (Ctrl + 0).
3. Close notifications / other tabs so nothing private pops up.
4. Keep the **admin** account ready — it is the only account that can open the admin page: **`ayman.alhendi.92.aa@gmail.com`** / **`Light1234`**.
   *(A normal customer account `demo@lightstore.sa` / `Light1234` also exists — useful to show that customers are denied the admin page.)*
5. Do a rehearsal once, then record. Target **1:30–1:50** so it stays under 2:00.

---

## Script

### 0:00–0:10 — Intro (Home page `/`)
**Show:** Home page.
**Say:**
> "Hi, this is Ayman Ibrahim Alhindi, student ID 2339267, section IS1. This is the Light Store project for CPIS-358, running locally on localhost port 8130: HTML, CSS and JavaScript with an ASP.NET Core 8, SQLite, cookies and sessions layer."

### 0:10–0:25 — Navigation
**Do:** Click **Shop** (scroll the product catalogue) → **About us** → **Log in** → **Sign up** → back to **Home** via the logo/header.
**Say:**
> "Every page shares the same header and footer navigation: Home, Shop, About us, and the account links. The header badge shows the live session status from the server."

### 0:25–0:45 — Validation
**Do:** Go to **Sign up** → click **Create account** with empty fields → the form shows red field highlighting and a custom message. Then type:
- Name `Ayman Test`, Email `demo@lightstore.sa` (already exists), Phone `0551234567`, City `Jeddah`, Password `Test1234`, Confirm `Test1234`, tick the terms box → **Create account**.
**Show:** the server error *"An account with this email already exists."*
**Say:**
> "The sign-up form is validated in JavaScript first, then again on the server. This email already exists in the Users table, so ASP.NET Core rejects it and keeps the values I typed. If I use a new email it inserts a new user row."

### 0:45–1:00 — Login
**Do:** Go to **Log in** → enter the admin account `ayman.alhendi.92.aa@gmail.com` / `Light1234` (**Keep me signed in** is already ticked) → **Log in**.
**Show:** redirected to **My account** with *"Signed in — Ayman Ibrahim Alhindi"* and **Role: Admin**. Point to the header: the **Log in** and **Sign up** buttons are gone and replaced by **Hi, Ayman** and **Log out** (the same happens on every page — Home, Shop, About us).
**Say:**
> "I log in with the admin account. ASP.NET checks the hashed password against the database and redirects me to My account — this account is the only one with the Admin role. After logging in, the Log in and Sign up buttons disappear from the header and become Hi, Ayman and Log out."

### 1:00–1:15 — Account settings, sessions & cookies
**Do:** On `/account` point to:
- **Account settings:** the **Edit account details** card (full name, email, phone, city → **Save changes**) and the **Change password** card (current password, new password, confirm → **Update password**)
- **Session** card (page views + session ID) and **Session values** table (UserId, UserName, UserEmail, Visits)
- **Cookies received by the server** table (`light_user`, `.LightStore.Session`, `light_last_visit`)
Then click **Switch to dark** → point to *Theme cookie: dark*.
**Say:**
> "Signed-in users can edit their own account details or change their password here — the values are validated, saved to the Users table, and my session is updated. This page also shows the live session values and every cookie the browser sends back. The session keeps the signed-in user and the page-view counter; the cookies remember me for 30 days and store the theme."

### 1:15–1:40 — Database CRUD (`/admin/products`)
**Do:** Click **Open admin (CRUD)**. (Only the admin account `ayman.alhendi.92.aa@gmail.com` sees this button and can open the admin page — a normal sign-up is a customer and gets “Access denied”.)
1. **Add:** In *Insert a product* type Name `Demo Mouse Pad`, Price `99`, Stock `5`, Description `Recorded for the demo`, then **INSERT row** → the green message *"INSERT: added …"* and the new row appear.
2. **Retrieve / search:** Type `Demo` in the search box → **Search** → only the new row shows.
3. **Edit:** Click **Edit** → change Price to `120` → **UPDATE row** → the price updates and the message *"UPDATE: saved changes …"* shows.
4. **Delete:** Click **Delete** on the new row → confirm the browser prompt → the row is removed.

**Say:**
> "This admin page runs all the database operations on the SQLite Products table through Entity Framework Core: insert a new product, search to retrieve it, edit it to update the price, and delete it. It is restricted to the admin account only — guest and customer sessions are rejected."

### 1:40–1:55 — Logout
**Do:** Go to **My account** → click **Log out & clear session**.
**Show:** the account page now shows **Guest**; open `/admin/products` and show that it redirects to the login page with *"Please log in with the admin account…"*.
**Say:**
> "Logging out clears the session and deletes the remember-me cookie. As a guest the admin page redirects me to the login page, so nobody can reach the database without the admin account."

### 1:55–2:00 — Close
**Say:**
> "The full code, database, reports and screenshots are on GitHub at github.com/ihtmp/LightStore-CPIS358. Thank you."

---

## Quick checklist (what the instructor asked to see)

- [ ] Navigation
- [ ] Validation (client + server)
- [ ] Login (header switches to Hi, name + Log out)
- [ ] Edit account details / change password (optional — `/account`)
- [ ] Database: add
- [ ] Database: retrieve / search
- [ ] Database: edit
- [ ] Database: delete
- [ ] Sessions
- [ ] Cookies
- [ ] Logout

## Tips

- Record in landscape, phone steady (stand or prop it), light on the laptop screen, no glare.
- Zoom the browser at 100–110 % so the text is readable on the video; do not show code or other tabs.
- Optional: open `http://<PC-IP>:8130` on your phone (same Wi-Fi, e.g. `http://192.168.3.4:8130`) and show the same signed-in session inside the ☰ menu.
- You do **not** have to show everything in the script word-for-word — the timings are a guide to stay under 2 minutes.
- **Before recording** you may delete `lightstore.db` so the catalogue starts clean (9 seeded products); the app recreates it on the next run.

## نسخة مختصرة للشرح بالعربي (اختياري)

1. **0:00** عرّف بنفسك: "أنا أيمن الهندي، الرقم الجامعي 2339267، شعبة IS1، مشروع Light Store لمادة CPIS-358، شغّال محليًا على localhost:8130".
2. **0:10** تنقّل بين الصفحات من الهيدر: Shop ← About us ← Log in ← Sign up ← Home.
3. **0:25** Sign up: اضغط Create account فارغ → يظهر الخطأ، ثم جرّب إيميل موجود `demo@lightstore.sa` → الخادم يرفضه ويحفظ القيم.
4. **0:45** Log in بحساب الأدمن `ayman.alhendi.92.aa@gmail.com / Light1234` (خيار "Keep me signed in" معلّم تلقائيًا) → ينقلك لصفحة My account (Role: Admin). لاحظ أن زرّي **Log in** و**Sign up** اختفوا من الهيدر واستُبدلوا بـ **Hi, Ayman** و**Log out** (على كل الصفحات، وعلى الجوال داخل قائمة ☰).
5. **1:00** صفحة الحساب: ورّق على قسم **Account settings** (تعديل بيانات الحساب + تغيير كلمة المرور)، ثم قيم الـ Session والـ Cookies، ثم اضغط Switch to dark لتغيير كوكي الثيم.
6. **1:15** Open admin (CRUD): أضف منتج `Demo Mouse Pad` بسعر 99 → ابحث عنه → Edit وغيّر السعر إلى 120 → Delete واحذفه.
7. **1:40** Log out & clear session → تصبح Guest، ولو فتحت `/admin/products` يحوّلك لصفحة تسجيل الدخول (الأدمن الوحيد هو `ayman.alhendi.92.aa@gmail.com`).
8. **1:55** اذكر رابط GitHub: `github.com/ihtmp/LightStore-CPIS358`.
