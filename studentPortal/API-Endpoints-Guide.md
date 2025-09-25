# 🔐 Student Portal API - Authentication Guide

## **Authentication Flow:**
1. **Register** → Create account (no token)
2. **Login** → Get JWT token
3. **Use Token** → Access protected endpoints

---

## **📋 Complete API Endpoints List**

### **🔓 Public Endpoints (No Authentication Required)**

#### **Authentication**
```
POST /api/auth/register
POST /api/auth/login
```

#### **Health Check**
```
GET /api/dashboard/health
```

---

### **🔒 Protected Endpoints (JWT Token Required)**

#### **Authentication**
```
GET /api/auth/profile
```

#### **Students Management**
```
GET    /api/students          - Get all students
GET    /api/students/{id}      - Get student by ID
POST   /api/students          - Create new student
PUT    /api/students/{id}      - Update student
DELETE /api/students/{id}      - Delete student
```

#### **Teachers Management**
```
GET    /api/teachers          - Get all teachers
GET    /api/teachers/{id}     - Get teacher by ID
POST   /api/teachers          - Create new teacher
PUT    /api/teachers/{id}     - Update teacher
DELETE /api/teachers/{id}     - Delete teacher
```

#### **Courses Management**
```
GET    /api/courses           - Get all courses
GET    /api/courses/{id}      - Get course by ID
POST   /api/courses           - Create new course
PUT    /api/courses/{id}      - Update course
DELETE /api/courses/{id}      - Delete course
```

#### **Dashboard & Analytics**
```
GET /api/dashboard            - Get complete dashboard data
```

---

## **🎯 What a Logged-in User Can Access:**

After successful login, a user with a valid JWT token can access:

### **✅ User Management**
- View their own profile
- Manage students (CRUD operations)
- Manage teachers (CRUD operations)
- Manage courses (CRUD operations)

### **✅ Analytics & Reporting**
- View dashboard statistics
- See course distribution by level
- View student distribution by department
- Access recent activities

### **✅ Total Protected Endpoints: 16**
- 1 Profile endpoint
- 5 Student endpoints
- 5 Teacher endpoints
- 5 Course endpoints
- 1 Dashboard endpoint

---

## **🚫 What Requires No Authentication:**

### **Public Access**
- User registration
- User login
- System health check

---

## **🔧 How to Use Protected Endpoints:**

### **1. Login to Get Token**
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123"
}

Response:
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2025-01-15T...",
  "user": { ... }
}
```

### **2. Use Token in Requests**
```http
GET /api/students
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

GET /api/dashboard
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## **📊 Summary:**

- **Total Endpoints**: 18
- **Public Endpoints**: 3 (register, login, health)
- **Protected Endpoints**: 15 (all CRUD operations + dashboard)
- **Authentication Required**: 83% of endpoints

**A logged-in user has access to the complete Student Portal functionality!** 🎉
