# Complete Profile Implementation Guide

## Overview
This document describes the implementation of the 5-step academy profile completion feature for TakwinFC.

## Features Implemented

### 1. Database Changes
- Added `NeedsProfileCompletion` and `ProfileCompletionStep` fields to `ApplicationUser` entity
- Extended `Academy` entity with all profile fields organized by steps
- Migration script: `Migrations/AddProfileCompletionFields.sql`

### 2. Login API Enhancement
**Updated Response Format:**
```json
{
  "result": {
    "code": 200,
    "message": "Login successful"
  },
  "data": {
    "accessToken": "...",
    "refreshToken": "...",
    "expiresAt": "2025-01-26T...",
    "user": {
      "id": "user-uuid",
      "fullName": "أحمد محمد",
      "email": "admin@academy.com",
      "role": "AcademyAdmin",
      "needsProfileCompletion": true,
      "profileCompletionStep": 0
    }
  }
}
```

### 3. Profile Completion Endpoints

#### Step 1: Basic Information
**POST** `/TakwinFCAPI/Academy/CompleteProfileStep1`

**Request:**
```json
{
  "academyName": "أكاديمية تكوين",
  "foundedYear": 2015,
  "commercialRegistration": "CR-123456",
  "taxNumber": "TAX-789012"
}
```

**Response:**
```json
{
  "result": { "code": 200, "message": "Step 1 saved successfully" },
  "data": { "currentStep": 1, "nextStep": 2 }
}
```

#### Step 2: Contact Information
**POST** `/TakwinFCAPI/Academy/CompleteProfileStep2`

**Request:**
```json
{
  "email": "contact@academy.com",
  "website": "www.takwin-academy.com",
  "phoneNumbers": ["0501234567", "0509876543"],
  "socialMedia": [
    { "platform": "twitter", "url": "https://twitter.com/takwin" },
    { "platform": "instagram", "url": "https://instagram.com/takwin" }
  ]
}
```

#### Step 3: Location
**POST** `/TakwinFCAPI/Academy/CompleteProfileStep3`

**Request:**
```json
{
  "country": "Egypt",
  "city": "Cairo",
  "district": "Nasr City",
  "address": "123 Main Street, Building 5",
  "latitude": 30.0444,
  "longitude": 31.2357
}
```

#### Step 4: Visual Identity
**POST** `/TakwinFCAPI/Academy/CompleteProfileStep4`

**Content-Type:** `multipart/form-data`

**Request:**
```
logo: File (max 5MB, PNG/JPG)
coverImage: File (max 5MB, PNG/JPG)
primaryColor: "#0fbd3b"
```

**Response:**
```json
{
  "result": { "code": 200, "message": "Step 4 saved successfully" },
  "data": {
    "currentStep": 4,
    "nextStep": 5,
    "logoUrl": "/uploads/academies/123/logo/abc.png",
    "coverImageUrl": "/uploads/academies/123/cover/xyz.jpg"
  }
}
```

#### Step 5: Description (Final Step)
**POST** `/TakwinFCAPI/Academy/CompleteProfileStep5`

**Request:**
```json
{
  "about": "نحن أكاديمية متخصصة في تدريب اللاعبين الشباب...",
  "facilities": "نمتلك ملعبين بمقاسات دولية...",
  "trainingPhilosophy": "نتبع منهجية تدريبية حديثة...",
  "achievements": "حصلنا على بطولة الدوري المحلي 2023..."
}
```

**Response:**
```json
{
  "result": { "code": 200, "message": "Profile completed successfully" },
  "data": {
    "profileCompleted": true,
    "academyId": 123
  }
}
```

**After Step 5:**
- `needsProfileCompletion` → `false`
- `profileCompletionStep` → `5`

## Files Created/Modified

### New Files Created:

#### DTOs
- `TakwinFC.Infrastructure/DTOs/AcademyDTOs/CompleteProfileStep1Dto.cs`
- `TakwinFC.Infrastructure/DTOs/AcademyDTOs/CompleteProfileStep2Dto.cs`
- `TakwinFC.Infrastructure/DTOs/AcademyDTOs/CompleteProfileStep3Dto.cs`
- `TakwinFC.Infrastructure/DTOs/AcademyDTOs/CompleteProfileStep4Dto.cs`
- `TakwinFC.Infrastructure/DTOs/AcademyDTOs/CompleteProfileStep5Dto.cs`

#### Commands
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep1Command/CompleteProfileStep1Command.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep1Command/CompleteProfileStep1Handler.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep2Command/CompleteProfileStep2Command.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep2Command/CompleteProfileStep2Handler.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep3Command/CompleteProfileStep3Command.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep3Command/CompleteProfileStep3Handler.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep4Command/CompleteProfileStep4Command.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep4Command/CompleteProfileStep4Handler.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep5Command/CompleteProfileStep5Command.cs`
- `TakwinFC.UseCases/AcademyCases/CompleteProfileStep5Command/CompleteProfileStep5Handler.cs`

#### Controllers
- `TakwinFC/Controllers/AcademyController.cs`

#### Services
- `TakwinFC.Infrastructure/Extensions/FileStorageService.cs`

#### Migration
- `Migrations/AddProfileCompletionFields.sql`

### Modified Files:

1. **TakwinFC.Data/DBEntities/Identity/ApplicationUser.cs**
   - Added `NeedsProfileCompletion` (bool, default: false)
   - Added `ProfileCompletionStep` (int, default: 0)

2. **TakwinFC.Data/DBEntities/Academy.cs**
   - Added fields for all 5 profile steps

3. **TakwinFC.Infrastructure/DTOs/AuthDTOs/LoginResponseDto.cs**
   - Added `User` property with `UserInfoDto`
   - Created `UserInfoDto` class with profile completion fields

4. **TakwinFC.UseCases/AuthCases/LoginCommand/LoginHandler.cs**
   - Updated to populate `UserInfoDto` in response

5. **TakwinFC.UseCases/AuthCases/RegisterUserCommand/RegisterUserHandler.cs**
   - Added initialization of `NeedsProfileCompletion` and `ProfileCompletionStep`

6. **TakwinFC.Infrastructure/Extensions/MessageLocalize.cs**
   - Added localization keys for profile completion messages

## Setup Instructions

### 1. Run Database Migration
```bash
# Using Entity Framework
dotnet ef migrations add AddProfileCompletionFields
dotnet ef database update

# OR execute SQL script directly
# Run: Migrations/AddProfileCompletionFields.sql
```

### 2. Register Services
Add to your dependency injection configuration:

```csharp
// In Program.cs or Startup.cs
services.AddScoped<IFileStorageService, FileStorageService>();
```

### 3. Add Configuration
Add to `appsettings.json`:

```json
{
  "FileStorage": {
    "UploadPath": "wwwroot/uploads"
  }
}
```

### 4. Create Upload Directory
```bash
mkdir -p wwwroot/uploads/academies
```

### 5. Add Localization Messages
Add these keys to your localization files (Arabic/English):

**Arabic (ar.json):**
```json
{
  "UserNotFound": "المستخدم غير موجود",
  "AcademyNotFound": "الأكاديمية غير موجودة",
  "Step1SavedSuccessfully": "تم حفظ الخطوة 1 بنجاح",
  "Step2SavedSuccessfully": "تم حفظ الخطوة 2 بنجاح",
  "Step3SavedSuccessfully": "تم حفظ الخطوة 3 بنجاح",
  "Step4SavedSuccessfully": "تم حفظ الخطوة 4 بنجاح",
  "ProfileCompletedSuccessfully": "تم إكمال الملف الشخصي بنجاح"
}
```

## Validation Rules

### Step 1 (Required)
- `academyName`: Required, 3-200 characters
- `foundedYear`: Required, valid year (1900-2100)
- `commercialRegistration`: Optional
- `taxNumber`: Optional

### Step 2 (Required)
- `email`: Required, valid email format
- `website`: Optional, valid URL
- `phoneNumbers`: At least 1 phone number required
- `socialMedia`: Optional

### Step 3 (Required)
- `country`: Required
- `city`: Required
- `district`: Required
- `address`: Required
- `latitude` & `longitude`: Optional

### Step 4 (Optional)
- `logo`: Image file (max 2-5MB, PNG/JPG)
- `coverImage`: Image file (max 5MB, PNG/JPG)
- `primaryColor`: Hex color code (e.g., #0fbd3b)

### Step 5 (Required)
- `about`: Required, max 2000 characters
- `facilities`: Optional, max 2000 characters
- `trainingPhilosophy`: Optional, max 2000 characters
- `achievements`: Optional, max 2000 characters

## Business Logic Flow

### On User Registration:
1. Create user account
2. Create academy with basic name
3. Set `needsProfileCompletion = true`
4. Set `profileCompletionStep = 0`

### On Login:
1. Return user info with `needsProfileCompletion` and `profileCompletionStep`
2. Frontend redirects to appropriate step if needed

### On Each Step Completion:
1. Validate and save data to Academy table
2. Increment `profileCompletionStep`
3. Return current and next step numbers

### On Final Step (Step 5):
1. Save description data
2. Set `needsProfileCompletion = false`
3. Set `profileCompletionStep = 5`
4. User can now access full dashboard

## Testing Checklist

- [ ] New user registration sets `needsProfileCompletion = true`
- [ ] Login returns correct `needsProfileCompletion` flag
- [ ] Each step API saves data correctly
- [ ] Step progression updates `profileCompletionStep`
- [ ] Final step sets `needsProfileCompletion = false`
- [ ] Completed users go directly to dashboard
- [ ] Incomplete users resume from their last step
- [ ] File upload works for logos and cover images
- [ ] JSON serialization works for phone numbers and social media
- [ ] Validation errors are returned properly
- [ ] Unauthorized users cannot access endpoints

## API Authentication
All profile completion endpoints require authentication using Bearer token:

```
Authorization: Bearer {accessToken}
```

The endpoints automatically get the user ID from the JWT token claims.

## Error Handling

All endpoints return standard `ResponseResult` format:

**Success Response:**
```json
{
  "result": { "code": 200, "message": "Success message" },
  "data": { ... }
}
```

**Error Response:**
```json
{
  "result": { "code": 400, "message": "Error message" },
  "data": null
}
```

## Next Steps

1. **Frontend Integration**: Update frontend to handle the new login response format
2. **Profile Resume**: Implement logic to redirect users to their last incomplete step
3. **Progress Indicator**: Show visual progress (1/5, 2/5, etc.)
4. **Skip Step 4**: Allow users to skip the optional visual identity step
5. **Edit Profile**: Create endpoints to edit completed profile sections
6. **Cloud Storage**: Integrate Azure Blob Storage or AWS S3 for production file uploads
7. **Image Optimization**: Add image compression before upload
8. **Audit Trail**: Log profile completion activities

## Notes

- Step 4 (Visual Identity) is optional, users can skip it
- All other steps (1, 2, 3, 5) are required
- File uploads are stored locally in `wwwroot/uploads` (change for production)
- Phone numbers and social media are stored as JSON strings in the database
- The system supports resuming from any step
