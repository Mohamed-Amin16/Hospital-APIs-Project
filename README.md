# Hospital Management System — Integrated Healthcare Backend API

A comprehensive backend platform built with **ASP.NET Core Web API** to manage end-to-end hospital and clinic operations, including patient and staff onboarding, doctor schedules and live appointment queues, clinical visits and prescriptions, radiology and laboratory workflows, pharmacy inventory tracking, role-based dashboards, and notifications.

Designed to connect patients, doctors, medical assistants, receptionists, lab/radiology/pharmacy staff, and administrators within a structured, workflow-driven medical system.

---

## Core Modules & Functional Scope

- **Authentication, Users & Role Onboarding**
  - User login, current user retrieval, email verification, and password change/forgot/verify-code/reset flows
  - Dedicated registration flows for patients, doctors, and employees alongside user profile access
- **Clinics, Doctors, Schedules & Assistants**
  - Clinic management and doctor listings (including patient-facing doctor views)
  - Doctor schedule management with monthly/date lookups and status updates
  - Medical assistant assignments (`assign`, `remove`, doctor lists by employee, assistant rosters, and doctor filtering) and employee directory management
- **Appointments, Live Queue & Clinical Visits**
  - Patient and reception/employee appointment booking, listing, lookup, cancellation/deletion, and latest patient appointment retrieval
  - Live queue operations supporting schedule queues, current patient lookup, starting/completing/delaying appointments, and real-time queue tracking
  - Clinical visit recording with diagnosis updates, prescription image handling, and visit lookups by appointment or ID
- **Prescriptions, Lab, Radiology & Pharmacy Inventory**
  - Prescription lookup (full history and latest patient prescription), dispense preview/details, and medication dispensing workflows
  - Laboratory and radiology test catalogs, diagnostic requests, result submission/updates, and patient test history endpoints
  - Medicine catalog and pharmacy inventory management with stock CRUD operations and near-expiry medicine tracking
- **Dashboards, Notifications & Support**
  - Operational and analytics dashboards covering overall stats, overview metrics, landing stats, and specialized radiology, lab, and pharmacy views
  - In-app notifications with unread counts and mark-all-as-read actions, plus hospital contact and support report submissions[cite: 10, 11, 12, 13, 14, 15, 16, 17, 18]

---

## Architecture & Engineering Highlights

- **Domain-Modular RESTful API:** Organized around distinct healthcare domains (`Auth`, `Patients`, `Doctors`, `DoctorSchedules`, `Assistants`, `Reception`, `Clinics`, `Appointments`, `Queue`, `Visits`, `Prescriptions`, `Lab`, `Radiology`, `Medicine`, `PharmacyInventory`, `Dashboard`, `Notification`, `Users`, `Employees`, `Contact`, `Support`)[cite: 10, 11, 12, 13, 14, 15, 16, 17, 18].
- **Operational State & Workflow Control:** Supports structured clinical and operational transitions across appointment queues, diagnostic requests, prescription dispensing, and schedules[cite: 11, 12, 13, 16, 17, 18].
- **Cross-Departmental Visibility:** Aggregates clinical, diagnostic, pharmacy, and general operational metrics into dedicated dashboard endpoints[cite: 11, 12, 13, 15].

---

## Live Links & Demo Access

- **Frontend Application:** https://hospital-syetem.vercel.app/
- **Swagger UI (API Documentation & Testing):** https://hospital16.runasp.net/swagger/index.html[cite: 10]
- **Demo Admin Credentials:**
  - **Email:** `admin@hospital.com`
  - **Password:** `Admin@123321`

> *Note: These credentials are intended for testing and demonstration purposes on the live environment.*
