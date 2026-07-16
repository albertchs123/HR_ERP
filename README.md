# HR ERP — Modular Monolith Learning Project

Aplikasi HR ERP sederhana (Departemen, Posisi, Shift, Karyawan, Cuti & Ijin) yang dibangun sebagai latihan refresh skill full-stack .NET: **backend modular monolith (.NET 9 Web API)**, **frontend Blazor Web App + Vue.js**, dan **mobile app Flutter**.

Proyek ini dikerjakan bertahap mengikuti kurikulum 10 modul (lihat [Status Modul](#status-modul) di bawah).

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

### Setup Backend

1. Clone repo, buka `HRErp.sln` di Visual Studio 2022.
2. Cek/samain connection string LocalDB di `appsettings.json` masing-masing service (`HRErp.Identity.Api`, `HRErp.Employee.Api`, `HRErp.Leave.Api`).
3. Jalankan migration EF Core per service (lewat Package Manager Console, pilih **Default Project** sesuai service-nya):
   ```powershell
   Update-Database -Context IdentityDbContext
   Update-Database -Context EmployeeDbContext
   Update-Database -Context LeaveDbContext
   ```
4. Klik kanan solution → **Configure Startup Projects** → pilih **Multiple startup projects**, set semua service (Identity, Employee, Leave, Gateway) + `HRErp.Web.Admin` ke **Start**. Set `launchBrowser: false` di `launchSettings.json` untuk service backend (biar cuma `Web.Admin` yang buka browser).
5. Tekan **F5**. Semua service + Web.Admin akan jalan bersamaan.
6. Browser terbuka ke halaman **Login** (`https://localhost:7001/login`).

### Akun Default

| Role | Username | Password | Catatan |
|---|---|---|---|
| SuperAdmin | `superadmin` | `Admin@123` | Akun admin murni, **tidak** punya data karyawan (tidak bisa dipakai untuk fitur self-service seperti Ajukan Cuti) |
| Employee | `k001` | `Employee@123` | Contoh akun karyawan yang sudah ter-link ke data `Employee` |

### Testing API lewat Postman

Import `HRErp-Postman-Collection-Full.json` ke Postman. Urutannya:
1. Jalankan request **Login (superadmin)** atau **Login (karyawan k001)** dulu — `accessToken` otomatis kesimpan ke collection variable lewat test script.
2. Request lain di folder Master Data / Employees / Leave / Permission otomatis pakai `{{accessToken}}` (Bearer auth level collection).
3. Beberapa request Create (Department/Position/Shift/Employee) otomatis nyimpen ID hasil create ke variable (`departmentId`, `positionId`, dst) buat dipakai request selanjutnya.

Variable `baseUrl` default-nya `http://localhost:5056` (port HTTP Gateway) — sesuaikan kalau port di komputer kamu beda (cek console `HRErp.Gateway` pas run, baris `Now listening on:`).

### Setup Mobile (Flutter)

Mobile app ada di folder `hr_erp_mobile`, konsumsi Gateway yang sama:
1. Emulator Android: `baseUrl` di `lib/services/api_client.dart` pakai `http://10.0.2.2:5056`.
2. HP fisik via USB: `baseUrl` pakai `http://localhost:5056`, lalu jalankan `adb reverse tcp:5056 tcp:5056` tiap kali kabel dicolok ulang.
3. HP fisik tanpa kabel (wireless debugging, Android 11+): pairing sekali lewat **Developer options → Wireless debugging**, sisanya sama seperti alur USB (tetap bisa pakai `adb reverse` lewat koneksi wireless).

Jalankan dengan:
```bash
flutter pub get
flutter run -d <device-id>
```

---

## Lisensi

Proyek pribadi untuk latihan — bebas dipakai/dimodifikasi untuk keperluan belajar.
