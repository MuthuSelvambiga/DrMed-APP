#  drMed API (ASP.NET Core Web API)

A role-based backend system for managing doctor appointments, built using ASP.NET Core, Entity Framework Core, and JWT Authentication.

---

##  Features

###  Authentication & Authorization
- JWT-based login system
- Role-based access control
- Roles:
  - **Admin**
  - **Doctor**
  - **Patient**

---

###  User Management
- Admin can:
  - Create Doctors
  - Create Patients
  - Create other Admins
- Patients can self-register
- Email validation rules:
  - Admin/Doctor → must use `@drmed.com`
  - Patient → cannot use `@drmed.com`

---

###  Appointment Management
- Book appointments using:
  -  Date
  -  Time Slot (30-minute intervals)
- Slot-based booking (no manual datetime entry)
- Prevents:
  - Double booking
  - Overlapping appointments

---

###  Doctor Actions
- View own appointments
- Confirm appointment
- Complete appointment

---

###  Patient Actions
- View their appointments with doctor details

---

###  Admin Actions
- Create users (Admin / Doctor / Patient)
- Cancel appointments
- Delete appointments

---

###  Slot System
- Available slots generated dynamically:
  - Time: **9:00 AM – 5:00 PM**
  - Interval: **30 minutes**
- API to fetch available slots before booking

---

##  Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt Password Hashing
- Swagger (API Testing)

---

##  Project Structure
drMedApp/
│
├── Controllers/
├── Domain/
│ ├── Entities/
│ ├── Enums/
├── Application/
│ ├── DTOs/
├── Infrastructure/
│ ├── Data/
├── Migrations/
├── Program.cs


---

##  Authentication Flow

1. Login via:

POST /api/Auth/login


2. Copy JWT token

3. Use in Swagger:

Authorize → Enter token


---

##  Important APIs

###  Auth
- `POST /api/Auth/login`

---

###  Users
- `POST /api/Users/create-admin`
- `POST /api/Users/create-doctor`
- `POST /api/Users/create-patient`

---

###  Appointments
- `POST /api/Appointments`
- `GET /api/Appointments`
- `GET /api/Appointments/my-doctor-appointments`
- `GET /api/Appointments/my-patient-appointments`

---

###  Slots
- `GET /api/Appointments/slots?doctorId=1&date=2026-04-18`

---

###  Status Updates
- `PUT /api/Appointments/{id}/confirm`
- `PUT /api/Appointments/{id}/complete`
- `PUT /api/Appointments/{id}/cancel`

---

###  Delete
- `DELETE /api/Appointments/{id}`

---

##  Sample Request

### Create Appointment

```json
{
  "doctorId": 2,
  "patientId": 3,
  "date": "2026-04-18",
  "slot": "10:30"
}








