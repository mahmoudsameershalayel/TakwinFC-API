# Password Reset & Change Password - Frontend Integration Guide

## Table of Contents
1. [Overview](#overview)
2. [API Configuration](#api-configuration)
3. [Forgot Password Flow](#forgot-password-flow)
4. [Reset Password Flow](#reset-password-flow)
5. [Change Password Flow](#change-password-flow)
6. [Password Requirements](#password-requirements)
7. [Error Handling](#error-handling)
8. [UI Examples](#ui-examples)
9. [Testing Scenarios](#testing-scenarios)

---

## Overview

This guide provides complete integration instructions for implementing Password Reset and Change Password features in the TakwinFC frontend application.

### Features Implemented
- "Forgot Password" flow with email-based reset
- Secure reset link with 1-hour expiration
- Password change requiring old password verification
- Password history validation (cannot reuse last 5 passwords)
- Bilingual email templates (Arabic/English)

---

## API Configuration

### Base URL
Configure based on your environment:

```javascript
// Development
const API_BASE_URL = 'http://localhost:5000';

// Production
const API_BASE_URL = 'https://your-production-api.com';
```

### Request Headers

All API requests require these headers:

```javascript
const headers = {
  'Content-Type': 'application/json',
  'Accept-Language': 'ar', // or 'en' for English
  // For authenticated endpoints only:
  'Authorization': `Bearer ${yourAuthToken}`
};
```

### Response Structure

All endpoints return responses in this format:

```json
{
  "result": {
    "code": 200,
    "isSuccess": true,
    "message": "Success message"
  },
  "data": true
}
```

---

## Forgot Password Flow

### 1. Request Password Reset

**Endpoint:** `POST /api/Auth/ForgotPassword`

**Authentication:** Not required

**Description:** Sends a password reset link to the user's email address.

#### Request Body

```json
{
  "email": "user@example.com"
}
```

#### Success Response (200 OK)

```json
{
  "result": {
    "code": 200,
    "isSuccess": true,
    "message": "Password reset email sent successfully"
  },
  "data": true
}
```

#### Error Responses

| Status Code | Message | Description |
|------------|---------|-------------|
| 500 | "Password reset failed" | Server error occurred |

#### Security Note
The API returns success even if the email doesn't exist in the system. This prevents email enumeration attacks.

#### Implementation Example

```javascript
async function requestPasswordReset(email) {
  try {
    const response = await fetch(`${API_BASE_URL}/api/Auth/ForgotPassword`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept-Language': 'ar' // or 'en'
      },
      body: JSON.stringify({ email })
    });

    const result = await response.json();

    if (result.result.isSuccess) {
      // Show success message
      showSuccessMessage('تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني');
      // Redirect to check email page
      window.location.href = '/check-email';
    } else {
      showErrorMessage(result.result.message);
    }
  } catch (error) {
    showErrorMessage('حدث خطأ أثناء إرسال الطلب');
    console.error('Password reset request error:', error);
  }
}
```

#### Email Details

Users will receive an email containing:
- Reset link valid for **1 hour**
- Link format: `http://localhost:8080/reset-password?userId={userId}&token={token}`
- Beautifully formatted HTML template with Arabic/English support

---

## Reset Password Flow

### 2. Reset Password with Token

**Endpoint:** `POST /api/Auth/ResetPassword`

**Authentication:** Not required

**Description:** Resets the user's password using the token received via email.

#### Request Body

```json
{
  "userId": "user-guid-here",
  "token": "reset-token-from-email",
  "newPassword": "NewSecureP@ss123"
}
```

#### Success Response (200 OK)

```json
{
  "result": {
    "code": 200,
    "isSuccess": true,
    "message": "Password reset successfully"
  },
  "data": true
}
```

#### Error Responses

| Status Code | Message | Description |
|------------|---------|-------------|
| 400 | "UserNotFound" | Invalid user ID |
| 400 | "Invalid or expired reset token" | Token expired (>1 hour) or invalid |
| 400 | "Cannot reuse any of your last 5 passwords" | Password was used recently |
| 400 | "Password reset failed" | Failed to update password |
| 400 | Password validation errors | Password doesn't meet requirements |

#### Implementation Example

```javascript
async function resetPassword(userId, token, newPassword) {
  try {
    const response = await fetch(`${API_BASE_URL}/api/Auth/ResetPassword`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept-Language': 'ar'
      },
      body: JSON.stringify({
        userId,
        token,
        newPassword
      })
    });

    const result = await response.json();

    if (result.result.isSuccess) {
      showSuccessMessage('تم إعادة تعيين كلمة المرور بنجاح');
      // Redirect to login
      window.location.href = '/login';
    } else {
      showErrorMessage(result.result.message);
    }
  } catch (error) {
    showErrorMessage('حدث خطأ أثناء إعادة تعيين كلمة المرور');
    console.error('Password reset error:', error);
  }
}

// Extract parameters from URL
function getResetPasswordParams() {
  const urlParams = new URLSearchParams(window.location.search);
  return {
    userId: urlParams.get('userId'),
    token: urlParams.get('token')
  };
}
```

---

## Change Password Flow

### 3. Change Password (Authenticated Users)

**Endpoint:** `POST /api/Auth/ChangePassword`

**Authentication:** Required (Bearer Token)

**Description:** Allows authenticated users to change their password.

#### Request Body

```json
{
  "oldPassword": "CurrentP@ss123",
  "newPassword": "NewSecureP@ss456",
  "confirmPassword": "NewSecureP@ss456"
}
```

#### Success Response (200 OK)

```json
{
  "result": {
    "code": 200,
    "isSuccess": true,
    "message": "Password changed successfully"
  },
  "data": true
}
```

#### Error Responses

| Status Code | Message | Description |
|------------|---------|-------------|
| 400 | "UserNotFound" | User not found |
| 400 | "Current password is incorrect" | Old password is wrong |
| 400 | "Cannot reuse any of your last 5 passwords" | Password was used recently |
| 400 | "Passwords do not match" | newPassword ≠ confirmPassword |
| 400 | Password validation errors | Password doesn't meet requirements |
| 401 | "Unauthorized" | Missing or invalid token |

#### Implementation Example

```javascript
async function changePassword(oldPassword, newPassword, confirmPassword) {
  try {
    // Get token from localStorage or your auth storage
    const token = localStorage.getItem('authToken');

    if (!token) {
      showErrorMessage('يرجى تسجيل الدخول أولاً');
      window.location.href = '/login';
      return;
    }

    const response = await fetch(`${API_BASE_URL}/api/Auth/ChangePassword`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept-Language': 'ar',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({
        oldPassword,
        newPassword,
        confirmPassword
      })
    });

    const result = await response.json();

    if (result.result.isSuccess) {
      showSuccessMessage('تم تغيير كلمة المرور بنجاح');
      // Optionally log out user
      // logout();
    } else {
      showErrorMessage(result.result.message);
    }
  } catch (error) {
    showErrorMessage('حدث خطأ أثناء تغيير كلمة المرور');
    console.error('Change password error:', error);
  }
}
```

---

## Password Requirements

All passwords must meet these criteria:

| Requirement | Rule |
|------------|------|
| **Minimum Length** | 8 characters |
| **Digit** | At least 1 digit (0-9) |
| **Special Character** | At least 1 non-alphanumeric (!@#$%^&*) |
| **Uppercase** | Not required |
| **Lowercase** | Not required |
| **History** | Cannot reuse last 5 passwords |

### Client-Side Validation

```javascript
function validatePassword(password) {
  const errors = [];

  if (password.length < 8) {
    errors.push('كلمة المرور يجب أن تكون 8 أحرف على الأقل');
  }

  if (!/\d/.test(password)) {
    errors.push('كلمة المرور يجب أن تحتوي على رقم واحد على الأقل');
  }

  if (!/[!@#$%^&*(),.?":{}|<>]/.test(password)) {
    errors.push('كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل');
  }

  return {
    isValid: errors.length === 0,
    errors
  };
}

// Usage example
const validation = validatePassword(userPassword);
if (!validation.isValid) {
  showErrorMessage(validation.errors.join('<br>'));
  return;
}
```

---

## Error Handling

### Localized Error Messages

| Error Key | Arabic (ar) | English (en) |
|-----------|------------|--------------|
| ForgotPasswordEmailSent | تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني | Password reset email sent successfully |
| InvalidOrExpiredResetToken | رابط إعادة التعيين غير صالح أو منتهي الصلاحية | Invalid or expired reset token |
| PasswordResetSuccessfully | تم إعادة تعيين كلمة المرور بنجاح | Password reset successfully |
| PasswordReusedFromHistory | لا يمكن استخدام أي من آخر 5 كلمات مرور | Cannot reuse any of your last 5 passwords |
| UserNotFound | المستخدم غير موجود | User not found |
| CurrentPasswordIncorrect | كلمة المرور الحالية غير صحيحة | Current password is incorrect |
| PasswordsDoNotMatch | كلمات المرور غير متطابقة | Passwords do not match |

### Error Handling Helper

```javascript
function handleApiError(response) {
  const message = response.result.message;

  // Token expired
  if (message.includes('expired') || message.includes('Invalid or expired')) {
    showErrorMessage('انتهت صلاحية الرابط. يرجى طلب رابط جديد.');
    setTimeout(() => {
      window.location.href = '/forgot-password';
    }, 3000);
    return;
  }

  // Password history violation
  if (message.includes('last 5 passwords')) {
    showErrorMessage('لا يمكن استخدام أي من آخر 5 كلمات مرور. يرجى اختيار كلمة مرور مختلفة.');
    return;
  }

  // Incorrect old password
  if (message.includes('Current password is incorrect')) {
    showErrorMessage('كلمة المرور الحالية غير صحيحة');
    return;
  }

  // Generic error
  showErrorMessage(message || 'حدث خطأ غير متوقع');
}
```

---

## UI Examples

### Forgot Password Form

```html
<!DOCTYPE html>
<html dir="rtl" lang="ar">
<head>
  <meta charset="UTF-8">
  <title>نسيت كلمة المرور</title>
  <style>
    .container { max-width: 400px; margin: 50px auto; padding: 20px; }
    .form-group { margin-bottom: 15px; }
    label { display: block; margin-bottom: 5px; font-weight: bold; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { width: 100%; padding: 12px; background: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer; }
    button:hover { background: #0056b3; }
    .back-link { display: block; text-align: center; margin-top: 15px; }
  </style>
</head>
<body>
  <div class="container">
    <h2>نسيت كلمة المرور؟</h2>
    <p>أدخل بريدك الإلكتروني وسنرسل لك رابط إعادة تعيين كلمة المرور</p>

    <form id="forgotPasswordForm">
      <div class="form-group">
        <label for="email">البريد الإلكتروني</label>
        <input
          type="email"
          id="email"
          name="email"
          required
          placeholder="example@domain.com"
        />
      </div>

      <button type="submit">إرسال رابط إعادة التعيين</button>

      <a href="/login" class="back-link">العودة إلى تسجيل الدخول</a>
    </form>
  </div>

  <script>
    const API_BASE_URL = 'http://localhost:5000';

    document.getElementById('forgotPasswordForm').addEventListener('submit', async (e) => {
      e.preventDefault();
      const email = document.getElementById('email').value;

      try {
        const response = await fetch(`${API_BASE_URL}/api/Auth/ForgotPassword`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'Accept-Language': 'ar'
          },
          body: JSON.stringify({ email })
        });

        const result = await response.json();

        if (result.result.isSuccess) {
          alert('تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني');
          window.location.href = '/check-email';
        } else {
          alert(result.result.message);
        }
      } catch (error) {
        alert('حدث خطأ أثناء إرسال الطلب');
        console.error(error);
      }
    });
  </script>
</body>
</html>
```

### Reset Password Form

```html
<!DOCTYPE html>
<html dir="rtl" lang="ar">
<head>
  <meta charset="UTF-8">
  <title>إعادة تعيين كلمة المرور</title>
  <style>
    .container { max-width: 400px; margin: 50px auto; padding: 20px; }
    .form-group { margin-bottom: 15px; }
    label { display: block; margin-bottom: 5px; font-weight: bold; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { width: 100%; padding: 12px; background: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer; }
    button:hover { background: #0056b3; }
    .password-requirements { margin-top: 5px; font-size: 12px; color: #666; }
  </style>
</head>
<body>
  <div class="container">
    <h2>إعادة تعيين كلمة المرور</h2>
    <p>أدخل كلمة المرور الجديدة</p>

    <form id="resetPasswordForm">
      <div class="form-group">
        <label for="newPassword">كلمة المرور الجديدة</label>
        <input
          type="password"
          id="newPassword"
          name="newPassword"
          required
        />
        <div class="password-requirements">
          • 8 أحرف على الأقل<br>
          • رقم واحد على الأقل<br>
          • رمز خاص واحد على الأقل (!@#$%^&*)
        </div>
      </div>

      <div class="form-group">
        <label for="confirmPassword">تأكيد كلمة المرور</label>
        <input
          type="password"
          id="confirmPassword"
          name="confirmPassword"
          required
        />
      </div>

      <button type="submit">إعادة تعيين كلمة المرور</button>
    </form>
  </div>

  <script>
    const API_BASE_URL = 'http://localhost:5000';

    // Extract userId and token from URL
    const urlParams = new URLSearchParams(window.location.search);
    const userId = urlParams.get('userId');
    const token = urlParams.get('token');

    function validatePassword(password) {
      const errors = [];
      if (password.length < 8) errors.push('كلمة المرور يجب أن تكون 8 أحرف على الأقل');
      if (!/\d/.test(password)) errors.push('كلمة المرور يجب أن تحتوي على رقم واحد على الأقل');
      if (!/[!@#$%^&*(),.?":{}|<>]/.test(password)) errors.push('كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل');
      return { isValid: errors.length === 0, errors };
    }

    document.getElementById('resetPasswordForm').addEventListener('submit', async (e) => {
      e.preventDefault();

      const newPassword = document.getElementById('newPassword').value;
      const confirmPassword = document.getElementById('confirmPassword').value;

      if (newPassword !== confirmPassword) {
        alert('كلمات المرور غير متطابقة');
        return;
      }

      const validation = validatePassword(newPassword);
      if (!validation.isValid) {
        alert(validation.errors.join('\n'));
        return;
      }

      try {
        const response = await fetch(`${API_BASE_URL}/api/Auth/ResetPassword`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'Accept-Language': 'ar'
          },
          body: JSON.stringify({ userId, token, newPassword })
        });

        const result = await response.json();

        if (result.result.isSuccess) {
          alert('تم إعادة تعيين كلمة المرور بنجاح');
          window.location.href = '/login';
        } else {
          alert(result.result.message);
        }
      } catch (error) {
        alert('حدث خطأ أثناء إعادة تعيين كلمة المرور');
        console.error(error);
      }
    });
  </script>
</body>
</html>
```

### Change Password Form (Authenticated)

```html
<!DOCTYPE html>
<html dir="rtl" lang="ar">
<head>
  <meta charset="UTF-8">
  <title>تغيير كلمة المرور</title>
  <style>
    .container { max-width: 400px; margin: 50px auto; padding: 20px; }
    .form-group { margin-bottom: 15px; }
    label { display: block; margin-bottom: 5px; font-weight: bold; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { width: 100%; padding: 12px; background: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer; }
    button:hover { background: #0056b3; }
    .password-requirements { margin-top: 5px; font-size: 12px; color: #666; }
  </style>
</head>
<body>
  <div class="container">
    <h2>تغيير كلمة المرور</h2>

    <form id="changePasswordForm">
      <div class="form-group">
        <label for="oldPassword">كلمة المرور الحالية</label>
        <input
          type="password"
          id="oldPassword"
          name="oldPassword"
          required
        />
      </div>

      <div class="form-group">
        <label for="newPassword">كلمة المرور الجديدة</label>
        <input
          type="password"
          id="newPassword"
          name="newPassword"
          required
        />
        <div class="password-requirements">
          • 8 أحرف على الأقل<br>
          • رقم واحد على الأقل<br>
          • رمز خاص واحد على الأقل (!@#$%^&*)<br>
          • لا يمكن استخدام آخر 5 كلمات مرور
        </div>
      </div>

      <div class="form-group">
        <label for="confirmPassword">تأكيد كلمة المرور الجديدة</label>
        <input
          type="password"
          id="confirmPassword"
          name="confirmPassword"
          required
        />
      </div>

      <button type="submit">تغيير كلمة المرور</button>
    </form>
  </div>

  <script>
    const API_BASE_URL = 'http://localhost:5000';

    function validatePassword(password) {
      const errors = [];
      if (password.length < 8) errors.push('كلمة المرور يجب أن تكون 8 أحرف على الأقل');
      if (!/\d/.test(password)) errors.push('كلمة المرور يجب أن تحتوي على رقم واحد على الأقل');
      if (!/[!@#$%^&*(),.?":{}|<>]/.test(password)) errors.push('كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل');
      return { isValid: errors.length === 0, errors };
    }

    document.getElementById('changePasswordForm').addEventListener('submit', async (e) => {
      e.preventDefault();

      const oldPassword = document.getElementById('oldPassword').value;
      const newPassword = document.getElementById('newPassword').value;
      const confirmPassword = document.getElementById('confirmPassword').value;

      if (newPassword !== confirmPassword) {
        alert('كلمات المرور غير متطابقة');
        return;
      }

      const validation = validatePassword(newPassword);
      if (!validation.isValid) {
        alert(validation.errors.join('\n'));
        return;
      }

      try {
        const token = localStorage.getItem('authToken'); // Your token storage

        if (!token) {
          alert('يرجى تسجيل الدخول أولاً');
          window.location.href = '/login';
          return;
        }

        const response = await fetch(`${API_BASE_URL}/api/Auth/ChangePassword`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'Accept-Language': 'ar',
            'Authorization': `Bearer ${token}`
          },
          body: JSON.stringify({ oldPassword, newPassword, confirmPassword })
        });

        const result = await response.json();

        if (result.result.isSuccess) {
          alert('تم تغيير كلمة المرور بنجاح');
          // Optionally redirect or logout
        } else {
          alert(result.result.message);
        }
      } catch (error) {
        alert('حدث خطأ أثناء تغيير كلمة المرور');
        console.error(error);
      }
    });
  </script>
</body>
</html>
```

---

## Testing Scenarios

### Forgot Password Testing

| Test Case | Expected Result |
|-----------|----------------|
| Valid email | Success message, email sent |
| Non-existent email | Success message (security feature) |
| Invalid email format | Client-side validation error |
| Empty email | Client-side validation error |

### Reset Password Testing

| Test Case | Expected Result |
|-----------|----------------|
| Valid token & password | Password reset successfully |
| Expired token (>1 hour) | "Invalid or expired reset token" |
| Invalid token format | "Invalid or expired reset token" |
| Password from history | "Cannot reuse any of your last 5 passwords" |
| Weak password (< 8 chars) | Validation error |
| Password without digit | Validation error |
| Password without special char | Validation error |
| Token already used | "Invalid or expired reset token" |

### Change Password Testing

| Test Case | Expected Result |
|-----------|----------------|
| Correct old password | Password changed successfully |
| Incorrect old password | "Current password is incorrect" |
| Password from history | "Cannot reuse any of your last 5 passwords" |
| Mismatched passwords | "Passwords do not match" |
| No authentication token | 401 Unauthorized |
| Weak password | Validation error |

---

## Quick Reference

### API Endpoints Summary

| Endpoint | Method | Auth Required | Purpose |
|----------|--------|---------------|---------|
| `/api/Auth/ForgotPassword` | POST | ❌ No | Request password reset |
| `/api/Auth/ResetPassword` | POST | ❌ No | Reset password with token |
| `/api/Auth/ChangePassword` | POST | ✅ Yes | Change password (authenticated) |

### Security Best Practices

- ✅ Never log passwords in console or analytics
- ✅ Clear password fields after submission
- ✅ Use HTTPS for all API calls
- ✅ Validate passwords on both client and server
- ✅ Show generic error messages for security
- ✅ Clear sensitive data from memory after use
- ✅ Use `type="password"` for all password inputs
- ✅ Implement client-side rate limiting on forms

---

## Support

For API issues or questions, contact the development team.

**Last Updated:** January 2026
