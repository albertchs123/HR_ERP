# HR ERP — Modular Monolith Learning Project

Aplikasi HR ERP sederhana (Departemen, Posisi, Shift, Karyawan, Cuti & Ijin) yang dibangun sebagai latihan refresh skill full-stack .NET: **backend modular monolith (.NET 9 Web API)**, **frontend Blazor Web App + Vue.js**, dan **mobile app Flutter**.

---

## Arsitektur

Modular monolith dengan beberapa service .NET 9 Web API terpisah, semua diakses lewat satu API Gateway (YARP), plus satu frontend Blazor dan satu mobile app Flutter yang keduanya bicara ke Gateway yang sama.

```
                        ┌──────────────────────┐
                        │   HRErp.Gateway       │  (YARP reverse proxy)
                        │  :7100 (https) /      │
                        │  :5056 (http)         │
                        └───────────┬───────────┘
                                    │
        ┌───────────────┬──────────┼──────────┬────────────────┐
        │               │          │          │                │
  Identity.Api    Employee.Api  Leave.Api  (Attendance.Api)     │
  (Auth + JWT)   (Dept/Pos/Shift/  (Cuti & Ijin)  belum dibuat  │
                  Karyawan)                                     │
        └───────────────┴──────────┴──────────────────────────┘
                     masing-masing punya DB sendiri (SQL Server LocalDB)

Frontend:
  HRErp.Web.Admin   → Blazor Web App (Interactive Server) + Vue.js untuk tabel interaktif
  hr_erp_mobile     → Flutter (Android), konsumsi Gateway yang sama
```

Setiap service punya database sendiri (`HRErpIdentityDb`, `HRErpEmployeeDb`, `HRErpLeaveDb`, dst) — komunikasi antar service lewat HTTP internal (JWT diteruskan dari pemanggil), bukan lewat shared database.

### Kenapa manual auth guard, bukan `[Authorize]` + `AuthorizeRouteView`?

`HRErp.Web.Admin` sengaja **tidak** memakai `AuthorizeRouteView`/`[Authorize]` bawaan Blazor Web App karena ada bug upstream ASP.NET Core (lihat [dotnet/aspnetcore#52063](https://github.com/dotnet/aspnetcore/issues/52063)) yang membuat `[AllowAnonymous]` tidak konsisten dijalankan saat prerendering. Sebagai gantinya, setiap halaman terproteksi mengecek `HttpContext.User` langsung lewat `IHttpContextAccessor` di `OnInitializedAsync`, lalu redirect manual (`NavigationManager.NavigateTo(..., forceLoad: true)`) kalau belum login / role tidak sesuai.

---

## Tech Stack

- **Backend:** .NET 9, ASP.NET Core Web API, Entity Framework Core (Code-First), JWT Bearer Auth, YARP Reverse Proxy
- **Database:** SQL Server (LocalDB)
- **Frontend Web:** Blazor Web App (Interactive Server render mode) + Vue.js 3 (via CDN) untuk komponen tabel interaktif (search/sort/pagination/CRUD)
- **Mobile:** Flutter (Android)
- **API Testing:** Postman

---

## Getting Started

### Prasyarat

- Visual Studio 2022 (dengan workload ASP.NET dan web development)
- .NET 9 SDK
- SQL Server LocalDB (biasanya sudah ikut ter-install bareng Visual Studio)
- Flutter SDK + Android SDK (kalau mau jalankan mobile app)

### Akun Default

| Role | Username | Password | Catatan |
|---|---|---|---|
| SuperAdmin | `superadmin` | `Admin@123` | Akun admin murni, **tidak** punya data karyawan (tidak bisa dipakai untuk fitur self-service seperti Ajukan Cuti) |
| Employee | `k001` | `Employee@123` | Contoh akun karyawan yang sudah ter-link ke data `Employee` |

---

## Cara Menjalankan Project (Step by Step)

### A. Clone & Buka Project

```bash
git clone <url-repo-kamu>
cd HRErp
```

Buka `HRErp.sln` (double-click, atau lewat Visual Studio 2022 → **File → Open → Project/Solution**).

### B. Restore Package

Visual Studio biasanya otomatis restore NuGet pas solution dibuka. Kalau enggak jalan otomatis, klik kanan **Solution 'HRErp'** di Solution Explorer → **Restore NuGet Packages**. Atau lewat terminal:

```powershell
dotnet restore
```

### C. Setup Database (cukup sekali di awal)

1. Buka **Package Manager Console**: menu **Tools → NuGet Package Manager → Package Manager Console**.
2. Di dropdown **Default project** (atas jendela PMC), pilih `HRErp.Identity.Api`, lalu jalankan:
   ```powershell
   Update-Database -Context IdentityDbContext
   ```
3. Ganti **Default project** ke `HRErp.Employee.Api`, jalankan:
   ```powershell
   Update-Database -Context EmployeeDbContext
   ```
4. Ganti **Default project** ke `HRErp.Leave.Api`, jalankan:
   ```powershell
   Update-Database -Context LeaveDbContext
   ```
   Tiap perintah otomatis bikin database baru (`HRErpIdentityDb`, `HRErpEmployeeDb`, `HRErpLeaveDb`) di LocalDB kalau belum ada — gak perlu bikin manual.

### D. Set Multiple Startup Projects (cukup sekali di awal)

1. Klik kanan **Solution 'HRErp'** di Solution Explorer → **Configure Startup Projects...**
2. Pilih radio button **Multiple startup projects**.
3. Di kolom **Action**, set ke **Start** untuk: `HRErp.Identity.Api`, `HRErp.Employee.Api`, `HRErp.Leave.Api`, `HRErp.Gateway`, `HRErp.Web.Admin`. Project lain (kalau ada) biarkan **None**.
4. Klik **OK**.
5. Biar gak kebuka 5 tab browser sekaligus tiap `F5`: untuk tiap project backend (Identity/Employee/Leave/Gateway), klik kanan project → **Properties** → tab **Debug** → **Open debug launch profiles UI**, uncheck/set `Launch Browser` ke off. Biarkan `HRErp.Web.Admin` tetap nyala (`launchBrowser: true`).

### E. Jalankan

1. Tekan **F5** (atau tombol ▶ hijau di toolbar).
2. Tunggu semua project build & start — beberapa jendela console hitam akan muncul (satu per service), plus tab Swagger buat masing-masing API.
3. Cek jendela console **HRErp.Gateway**, pastikan ada baris:
   ```
   Now listening on: https://localhost:7100
   Now listening on: http://localhost:5056
   ```
4. Browser otomatis kebuka ke `https://localhost:7001/login` (halaman Login `HRErp.Web.Admin`).
5. Login pakai `superadmin` / `Admin@123` → harus masuk ke halaman Dashboard.

### F. Stop & Jalankan Ulang

- Stop: klik tombol **■ (Stop)** merah di toolbar VS2022, atau tekan `Shift+F5`.
- Run ulang: cukup **F5** lagi — langkah C (database) dan D (startup projects) cukup sekali di awal, gak perlu diulang tiap run.

---

### G. Menjalankan Mobile App (Flutter)

Backend (langkah E di atas) **harus sudah jalan** sebelum menjalankan mobile.

**Opsi 1 — Emulator Android:**

```bash
cd hr_erp_mobile
flutter pub get
flutter emulators --launch <nama-emulator>
flutter run
```

Pastikan `baseUrl` di `lib/services/api_client.dart` = `http://10.0.2.2:5056` (alamat khusus emulator).

**Opsi 2 — HP fisik via kabel USB:**

1. Di HP: aktifkan **Developer options → USB debugging**, lalu colok kabel data ke laptop.
2. Cek HP terdeteksi:
   ```powershell
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
   ```
   Kalau statusnya `unauthorized`, unlock HP dan tap **Allow** pada popup yang muncul, lalu jalankan lagi perintah di atas.
3. Forward port (wajib diulang tiap kabel dicolok ulang / laptop restart):
   ```powershell
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" reverse tcp:5056 tcp:5056
   ```
   Gak ada output artinya berhasil.
4. Pastikan `baseUrl` di `lib/services/api_client.dart` = `http://localhost:5056`.
5. Jalankan:
   ```bash
   cd hr_erp_mobile
   flutter pub get
   flutter devices
   flutter run -d <device-id>
   ```
   `<device-id>` didapat dari output `flutter devices`.

**Opsi 3 — HP fisik tanpa kabel (Wireless debugging, Android 11+):**

1. Di HP: **Developer options → Wireless debugging** → nyalakan toggle, tap tulisannya buat masuk ke halaman detail.
2. Tap **Pair device with pairing code** → catat `IP:PORT` dan kode 6 digit yang muncul di dialog.
3. Pastikan HP & laptop konek ke **WiFi yang sama**, lalu di laptop:
   ```powershell
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" pair IP:PORT
   ```
   masukkan kode 6 digit saat diminta.
4. Balik ke halaman utama **Wireless debugging** di HP, catat `IP:PORT` yang baru (beda dari yang dipakai buat pairing), lalu:
   ```powershell
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" connect IP:PORT
   ```
5. Cek `adb devices` — HP harus berstatus `device`. Lanjut sama seperti **Opsi 2 langkah 3-5** (`adb reverse`, `baseUrl` tetap `localhost`, `flutter run`).

> Kalau pairing/connect gagal terus, kemungkinan WiFi-nya mengaktifkan "client isolation" (umum di WiFi publik/cafe) yang memblokir device saling connect. Solusinya: pakai Hotspot dari HP sendiri, sambungkan laptop ke situ, ulangi dari langkah 1.

**Perintah selama aplikasi jalan** (ketik langsung di terminal yang sama, gak perlu Enter dulu):

| Tombol | Fungsi |
|---|---|
| `r` | Hot reload — apply perubahan kode Dart, state gak hilang |
| `R` (kapital) | Hot restart — restart app dari awal, state hilang |
| `q` | Quit — hentikan sepenuhnya, app di HP/emulator ikut tertutup |

**Login test di mobile:**

- Akun karyawan (buat lihat halaman Profil): `k001` / `Employee@123`
- Akun admin (gak punya data karyawan — jangan dipakai buat tes Profil): `superadmin` / `Admin@123`

---

### Testing API lewat Postman

Import `HRErp-Postman-Collection-Full.json` ke Postman. Urutannya:
1. Jalankan request **Login (superadmin)** atau **Login (karyawan k001)** dulu — `accessToken` otomatis kesimpan ke collection variable lewat test script.
2. Request lain di folder Master Data / Employees / Leave / Permission otomatis pakai `{{accessToken}}` (Bearer auth level collection).
3. Beberapa request Create (Department/Position/Shift/Employee) otomatis nyimpen ID hasil create ke variable (`departmentId`, `positionId`, dst) buat dipakai request selanjutnya.

Variable `baseUrl` default-nya `http://localhost:5056` (port HTTP Gateway) — sesuaikan kalau port di komputer kamu beda (cek console `HRErp.Gateway` pas run, baris `Now listening on:`).

---

## Lisensi

Proyek pribadi untuk latihan — bebas dipakai/dimodifikasi untuk keperluan belajar.
