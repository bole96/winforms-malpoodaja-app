# Maloprodaja - WinForms aplikacija

## 📌 Opis projekta
Ovo je desktop aplikacija razvijena u C# WinForms tehnologiji za upravljanje artiklima i popustima u maloprodaji. Aplikacija koristi SQL Server bazu i ADO.NET za komunikaciju sa bazom.

---

## 🛠 Tehnologije
- C#
- WinForms (.NET Framework)
- SQL Server
- ADO.NET

---

## ⚙️ Funkcionalnosti
- Prikaz svih artikala u DataGridView
- Dodavanje, izmena i brisanje artikala
- Povezivanje artikala sa popustima (Foreign Key)
- ComboBox prikaz popusta
- Računanje statistike (count, max, average cena)
- Pretraga i filtriranje po popustu
- Automatsko čuvanje izmena u bazi

---

## 🗄 Baza podataka
Baza sadrži dve glavne tabele:

- **Artikli**
  - ArtikalID (PK)
  - Naziv
  - Cena
  - Popust (FK)

- **Popusti**
  - PopustID (PK)
  - Opis
  - Visina

Relacija:  
Jedan popust → više artikala

---

## 🚀 Pokretanje projekta
1. Instalirati SQL Server Express
2. Pokrenuti `Maloprodaja.sql` skriptu
3. Podesiti connection string u `App.config`
4. Pokrenuti projekat u Visual Studio

---

## 🖼 Screenshot

![Aplikacija](screenshots/Aplikacija.png)

---

## 👨‍💻 Autor
Aleksa Bošković
