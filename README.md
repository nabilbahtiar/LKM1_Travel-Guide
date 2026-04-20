# LKM 1

## Deskripsi Project
Project ini adalah implementasi REST API untuk Sistem Manajemen Travel Guide.
Domain ini dipilih untuk mensimulasikan alur kerja pemesanan jasa guide wisata yang mencakup pengelolaan data pengguna, guide, destinasi wisata, transaksi booking dan review.

## Teknologi yang Digunakan
- Bahasa: C#
- Framework: ASP.NET Core Web API
- Database: PostgreSQL
- Saya menggunakan Dapper juga untuk menjalankan query secara langsung dengan tetap aman menggunakan parameterized query 

---

## Langkah Instalasi dan Menjalankan Project
1. Clone repositori ini ke direktori lokal
2. Pastikan PostgreSQL sudah berjalan, buat database baru bernama 'travel_db', dan salin isi file `database.sql`, eksekusi isinya di PostgreSQL
3. Buka file `appsettings.json`, sesuaikan ConnectionStrings dengan database Anda.
4. Buka file `.sln` di Visual Studio 2022, lalu tekan **F5**.
5. Browser akan otomatis membuka halaman Swagger UI untuk pengujian API. Atau buka secara menual dengan link berikut: 
   ```bash
   http://localhost:5000/swagger/index.html
   ```

---

## Cara import database
1. Buka pgAdmin atau tool PostgreSQL lainnya
2. Buat database baru bernama 'travel_db'
3. Buka Query Tool pada database tersebut
4. Cari file `database.sql` di root folder project 
5. Salin dan tempel seluruh isi file tersebut ke Query Tool
6. Klik Execute (F5)
7. Database siap digunakan dengan 5 tabel dan sudah dilengkapi dengan data dummy

---

## Daftar Endpoint Lengkap (Total 25 Endpoint)

### Manajemen User
| Method | URL | Keterangan |
|--------|-----|------------|
| GET | /api/user | Mengambil seluruh data user |
| GET | /api/user/{id} | Mengambil user berdasarkan ID |
| POST | /api/user | Menambahkan user baru |
| PUT | /api/user/{id} | Mengupdate data user berdasarkan ID|
| DELETE | /api/user/{id} | Menghapus user berdasarkan ID |

---

### Manajemen Guide
| Method | URL | Keterangan |
|--------|-----|------------|
| GET | /api/guide | Mengambil seluruh guide |
| GET | /api/guide/{id} | Mengambil guide berdasarkan ID |
| POST | /api/guide | Menambahkan guide |
| PUT | /api/guide/{id} | Mengupdate guide berdasarkan ID |
| DELETE | /api/guide/{id} | Menghapus guide berdasarkan ID |

---

### Manajemen Destination
| Method | URL | Keterangan |
|--------|-----|------------|
| GET | /api/destination | Mengambil seluruh destinasi  |
| GET | /api/destination/{id} | Mengambil destinasi berdasarkan ID |
| POST | /api/destination | Menambahkan destinasi |
| PUT | /api/destination/{id} | Mengupdate destinasi berdasarkan ID |
| DELETE | /api/destination/{id} | Menghapus destinasi berdasarkan ID |

---

### Transaksi Booking
| Method | URL | Keterangan |
|--------|-----|------------|
| GET | /api/booking | Melihat semua booking |
| GET | /api/booking/{id} | Detail booking berdasarkan ID |
| POST | /api/booking | Membuat booking baru |
| PUT | /api/booking/{id} | Mengupdate booking berdasarkan ID |
| DELETE | /api/booking/{id} | Menghapus booking berdasarkan ID |

---

## Link Video Presentasi
Video presentasi project ini dapat diakses pada link di bawah ini:

[Tonton Video Presentasi di YouTube](https://youtu.be/GENPu8fBYSw)