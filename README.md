# ShopEase - Login System with Roles and Session

OOP2 Lab 09 individual assignment
**Name:** Tahmid Ul Islam  **ID:** <24-59224-3>

A C# Windows Forms application with SQL Server, with three user roles.

## Features
- Registration with input validation and duplicate username/email checks
- Passwords stored as SHA-256 hashes
- Login locks after 3 failed attempts
- New shop owners need Super Admin approval
- Super Admin can search, filter, approve and suspend users
- A different dashboard for each role
- Session keeps the current user until logout
- SQL injection demo (unsafe and safe login)

## OOP concepts
- Abstraction: abstract `User` class
- Inheritance: `SuperAdmin`, `ShopOwner`, `Customer`
- Polymorphism: `CreateDashboard()`
- Encapsulation: properties with private setters

## How to run
1. Run `database/schema.sql` in SSMS.
2. In `App.config`, change `Data Source` to your SQL Server name.
3. Open the solution in Visual Studio and press F5.

## Sample accounts
| Username | Password | Role |
|---|---|---|
| admin | 1234 | Super Admin |
| karim | 1234 | Shop Owner |
| rafi | 1234 | Customer |

## Screenshots
### Login
![Login](screenshots/login.png)
### Registration
![Register](screenshots/register.png)
### Super Admin
![Super Admin](screenshots/admin.png)
### Shop Owner
![Shop Owner](screenshots/owner.png)
### Customer
![Customer](screenshots/customer.png)
### SQL Injection Demo
![Injection](screenshots/injection.png)