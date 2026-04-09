# Testing: Digital Content Store

## Overview
ASP.NET Core 8.0 MVC app with Identity authentication, SQLite database, role-based access control, and Bootstrap 5 UI.

## Prerequisites
- .NET 8.0 SDK installed
- SQLite (embedded, no separate install needed)

## Setup
```bash
cd DigitalContentStore
source ~/.bashrc  # ensure dotnet is on PATH
dotnet ef database update  # apply migrations
ASPNETCORE_ENVIRONMENT=Development dotnet run --urls="http://localhost:5051"
```

The app runs on **http://localhost:5051** by default (configured in `Properties/launchSettings.json`).

## Test Accounts
Default admin credentials are seeded in `Program.cs` (look for the admin seeding block). Additional accounts can be created via the Register page.

Password requirements: min 6 chars, uppercase, lowercase, digit (no special char required).

## Roles
- **Admin**: Full access — Learners, Content Creators, Deleted Records (audit trail), Contents, Promotions
- **Learner**: Can view Learners list, browse/purchase content
- **ContentCreator**: Can manage Content Creators, create content

## Key Test Flows

### 1. Homepage & Carousel
- Navigate to `/` — verify 3 carousel slides (Learn Without Limits, Become a Creator, Special Promotions)
- Featured Content section shows content marked as `IsFeatured`

### 2. Authentication
- Login at `/Account/Login`
- Register at `/Account/Register` — role dropdown: Learner, Content Creator, Administrator
- After login, navbar shows role badge (Admin/Learner/Creator) and role-specific nav items

### 3. CRUD Operations
- **Learners** (`/Learners`): Admin/Learner roles can view; supports search, sort, image upload
- **Content Creators** (`/ContentCreators`): All authenticated users can view; supports search, sort, image upload
- **Contents** (`/Contents`): Browse, create, edit, delete; supports image upload, Featured flag, price in ZAR
- **Promotions** (`/Promotions`): CRUD with date range, discount percentage, event type

### 4. Purchase Simulation
- As a Learner, browse content > View Details > click "Purchase Now (Simulation)"
- After purchase, button changes to "You have purchased this content!"
- Purchase lookup matches `User.Identity.Name` to `Learner.Email` — ensure emails match

### 5. Soft-Delete Audit Trail
- As Admin, delete a Learner or Content Creator
- Navigate to `/DeletedRecords` (Admin-only) — verify deletion logged with record type, details, deleted by, role, timestamp

### 6. Contact Form
- Navigate to `/Home/Contact`
- Fill and submit — form clears on success (data saved to ContactMessages table)
- Note: Success alert may not always be visible after redirect

## Image Upload Directories
Images are stored in `wwwroot/images/{learners,creators,contents,promotions}/` with Guid-based filenames.

## Known Issues / Tips
- Port conflicts: If port 5051 is in use, kill with `fuser -k 5051/tcp` before restarting
- The `dotnet-ef` tool must be installed for migrations: `dotnet tool install --global dotnet-ef`
- Browser autocomplete dropdowns may interfere with form filling during testing — press Escape to dismiss
- Contact form TempData success message might not render visibly after redirect — verify via DB or server logs

## Devin Secrets Needed
None — the app uses local SQLite and seeded admin credentials (see Program.cs).
