# ბლოგის მართვის API (Blog Management System)

ეს არის .NET Web API პროექტი, რომელიც შექმნილია ბლოგის პოსტების მართვისთვის. პროექტში რეალიზებულია CRUD ოპერაციები და ავტორიზაციის მექანიზმები.

## გამოყენებული ტექნოლოგიები
* Framework: .NET Web API
* ORM: Entity Framework Core
* Database: In memory database
* Tools: Swagger UI

## ავტორიზაცია და როლები
პროექტში ინტეგრირებულია როლებზე დაფუძნებული წვდომის კონტროლი (Role-based Authorization):
* მომხმარებელი: წვდომა აქვს პოსტების ნახვაზე (Get მეთოდები).
* ადმინისტრატორი: აქვს სრული უფლებები პოსტების შექმნაზე, რედაქტირებასა და წაშლაზე (Post, Put, Delete მეთოდები).

### ტესტირებისთვის წინასწარ შექმნილი ადმინისტრატორის ანგარიში:
Username : "Admin", Password : "password123", Role : "Admin"
Username : "user", Password : "password123", Role : "User" 
Username : "guest", Password : "password123", Role : "guest"

## შესაძლო შეცდომების კოდები (Status Codes)
* 401 Unauthorized: მომხმარებელი არ არის ავტორიზებული.
* 403 Forbidden: მომხმარებელს არ აქვს შესაბამისი როლი (ადმინისტრატორის უფლებები) მოთხოვნის შესასრულებლად.

