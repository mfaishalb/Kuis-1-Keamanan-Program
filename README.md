# Inisialisasi Database MySQL (XAMPP) untuk Aplikasi Kuis1
Muhammad Faishal
2322101946 

📌 Setup Database MySQL untuk Aplikasi Kuis1

Aplikasi Kuis1 memakai MySQL sebagai storage utama untuk dua jenis data:

Users → berisi username, salt, dan hash password

Notes → menyimpan catatan yang sudah terenkripsi (AES-GCM)

Panduan ini membantu menyiapkan database MySQL agar aplikasi dapat langsung digunakan.

🔧 1. Yang Dibutuhkan

Sebelum mulai, pastikan:

XAMPP sudah terpasang di komputer.

Service MySQL dapat dijalankan melalui XAMPP.

Project C# sudah terinstall paket NuGet:

MySql.Data

▶️ 2. Menjalankan MySQL di XAMPP

Buka XAMPP Control Panel.

Temukan modul MySQL, lalu tekan Start.
Jika berhasil, indikator akan berubah warna hijau dengan status Running.

Jika ingin membuka phpMyAdmin, tekan tombol Admin di baris yang sama.

🗄️ 3. Membuat Database & Tabel Lewat phpMyAdmin

Akses phpMyAdmin:

Dari XAMPP, klik Admin pada bagian MySQL, atau

Buka manual di browser: http://localhost/phpmyadmin

Setelah masuk phpMyAdmin, pilih tab SQL di bagian atas.

Salin perintah SQL berikut, lalu jalankan:

CREATE DATABASE IF NOT EXISTS kuis1_db;
USE kuis1_db;

CREATE TABLE IF NOT EXISTS Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordSalt VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL
);

CREATE TABLE IF NOT EXISTS Notes (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Title VARCHAR(100) NOT NULL,
    Category VARCHAR(50),
    CiphertextBase64 TEXT NOT NULL,
    NonceBase64 VARCHAR(255) NOT NULL,
    TagBase64 VARCHAR(255) NOT NULL,
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);