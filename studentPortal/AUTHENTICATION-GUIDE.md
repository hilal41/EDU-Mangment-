# Student Portal Authentication Guide

## Overview

The Student Portal API uses JWT (JSON Web Token) based authentication to secure all endpoints. When a user logs in with valid credentials, they receive a JWT token that allows them to access all protected endpoints in the application.

## How Authentication Works

### 1. User Registration
- **Endpoint**: `POST /api/auth/register`
- **Purpose**: Create a new user account
- **Authentication Required**: No
- **Response**: User information (no token generated)

### 2. User Login
- **Endpoint**: `POST /api/auth/login`
- **Purpose**: Authenticate user and receive JWT token
- **Authentication Required**: No
- **Response**: JWT token, user information, and token expiration

### 3. Accessing Protected Endpoints
- **Authentication Required**: Yes
- **Method**: Include JWT token in Authorization header
- **Format**: `Authorization: Bearer YOUR_JWT_TOKEN_HERE`

## Protected Endpoints

All the following endpoints require a valid JWT token:

### Authentication Endpoints
- `GET /api/auth/profile` - Get current user profile

### Student Management
- `GET /api/students` - Get all students
- `GET /api/students/{id}` - Get student by ID
- `POST /api/students` - Create new student
- `PUT /api/students/{id}` - Update student
- `DELETE /api/students/{id}` - Delete student

### Teacher Management
- `GET /api/teachers` - Get all teachers
- `GET /api/teachers/{id}` - Get teacher by ID
- `POST /api/teachers` - Create new teacher
- `PUT /api/teachers/{id}` - Update teacher
- `DELETE /api/teachers/{id}` - Delete teacher

### Course Management
- `GET /api/courses` - Get all courses
- `GET /api/courses/{id}` - Get course by ID
- `POST /api/courses` - Create new course
- `PUT /api/courses/{id}` - Update course
- `DELETE /api/courses/{id}` - Delete course

### Dashboard
- `GET /api/dashboard` - Get dashboard data
- `GET /api/dashboard/health` - Health check (no authentication required)

## JWT Token Details

### Token Configuration
- **Secret Key**: Configured in `appsettings.json`
- **Issuer**: "StudentPortal"
- **Audience**: "StudentPortalUsers"
- **Expiration**: 24 hours (configurable)
- **Algorithm**: HMAC SHA256

### Token Claims
The JWT token contains the following claims:
- `NameIdentifier`: User ID
- `Email`: User email
- `Name`: Full name (FirstName LastName)
- `FirstName`: User's first name
- `LastName`: User's last name
- `Role`: User roles (if any)

## Usage Examples

### 1. Register a New User
```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "Password123!"
}
```

### 2. Login and Get Token
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "Password123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "",
  "expiresAt": "2024-01-16T10:30:00Z",
  "user": {
    "id": "user-id-here",
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "createdAt": "2024-01-15T10:30:00Z",
    "lastLoginAt": "2024-01-15T10:30:00Z"
  }
}
```

### 3. Access Protected Endpoints
```http
GET /api/students
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Error Responses

### 401 Unauthorized
- **Cause**: Missing or invalid JWT token
- **Response**: 
```json
{
  "message": "Unauthorized"
}
```

### 400 Bad Request
- **Cause**: Invalid login credentials or registration data
- **Response**:
```json
{
  "success": false,
  "message": "Invalid email or password"
}
```

## Security Features

1. **Password Requirements**:
   - Minimum 6 characters
   - Must contain uppercase letter
   - Must contain lowercase letter
   - Must contain digit
   - Must contain unique character

2. **Account Security**:
   - Account lockout after 5 failed attempts
   - 5-minute lockout duration
   - Unique email requirement

3. **Token Security**:
   - Tokens expire after 24 hours
   - Tokens are signed with HMAC SHA256
   - No clock skew tolerance

## Testing Authentication

Use the provided `test-authentication.http` file to test the authentication flow:

1. Register a new user
2. Login to get a JWT token
3. Use the token to access protected endpoints
4. Test unauthorized access (should return 401)

## Frontend Integration

When integrating with a frontend application:

1. Store the JWT token securely (localStorage, sessionStorage, or secure cookie)
2. Include the token in the Authorization header for all API requests
3. Handle token expiration by redirecting to login
4. Implement automatic token refresh if needed

## Configuration

JWT settings can be configured in `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "StudentPortal",
    "Audience": "StudentPortalUsers",
    "ExpiryHours": "24"
  }
}
```

## Troubleshooting

### Common Issues

1. **401 Unauthorized**: Check if the token is included in the Authorization header
2. **Token Expired**: Login again to get a new token
3. **Invalid Token**: Ensure the token is copied correctly from the login response
4. **CORS Issues**: Make sure CORS is properly configured for your frontend domain

### Debug Steps

1. Verify the token is being sent in the Authorization header
2. Check if the token has expired
3. Ensure the JWT secret key matches between token generation and validation
4. Verify the issuer and audience settings
