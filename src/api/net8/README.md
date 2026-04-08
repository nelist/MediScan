# MediScan Backend API

## Overview
.NET 8.0 Web API for MediScan AI Medical Image Diagnosis application.

## Tech Stack
- .NET 8.0
- Entity Framework Core (PostgreSQL)
- Supabase SDK v2.0 (Database + Authentication)
- JWT Authentication
- Swagger API Documentation

## Project Structure
```
backend/
├── Controllers/           # API Controllers
│   ├── AuthController.cs    # Authentication endpoints
│   ├── AnalysisController.cs # AI Analysis endpoints
│   ├── ReportController.cs   # Report management
│   ├── PaymentController.cs  # Payment & recharge
│   ├── MedicalController.cs   # Medical assistance
│   ├── ConfigController.cs   # System configuration
│   └── UploadController.cs    # File upload
├── Models/               # Entity models
├── Services/             # Business logic
├── DTOs/                 # Data transfer objects
├── Data/                 # Database context
└── Utils/                # Utilities
```

## API Endpoints

### Authentication `/api/auth/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /sendPhoneCode | Send SMS verification code |
| POST | /phoneLogin | Login with phone + code |
| POST | /sendEmailCode | Send email verification code |
| POST | /register/email | Register with email |
| POST | /login/email | Login with email |
| POST | /login/wechat | WeChat login |
| GET | /userInfo | Get user info |
| GET | /accountInfo | Get balance & free times |

### Analysis `/api/analysis/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /start | Start AI analysis |
| GET | /progress/{id} | Get analysis progress |
| GET | /result/{id} | Get analysis result |
| GET | /history | Get analysis history |

### Report `/api/report/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /{id} | Get report detail |
| POST | /export/{id} | Export PDF |
| POST | /share/{id} | Generate share link |

### Payment `/api/payment/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /balance | Get balance |
| GET | /packages | Get recharge packages |
| POST | /create-order | Create order |
| POST | /wechat | WeChat Pay |
| POST | /wechat/callback | WeChat callback |
| POST | /alipay/callback | Alipay callback |
| GET | /history | Get recharge history |

### Medical `/api/medical/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /departments | Get department list |
| GET | /hospitals | Get hospital list |
| GET | /hospital/{id} | Get hospital detail |

### Config `/api/config/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /free-quota | Get free quota config |
| GET | /packages | Get package config |
| GET | /system | Get system config |

### Upload `/api/upload/*`
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /image | Upload single image |
| POST | /images | Upload multiple images |
| DELETE | /image | Delete image |

## Running

```bash
# Restore dependencies
cd backend
dotnet restore

# Run development server
dotnet run

# Access Swagger UI
# http://localhost:5000/swagger
```

## Configuration
Edit `appsettings.json` to configure:
- Database connection
- JWT settings
- Supabase (for email authentication)
- Third-party API keys (WeChat, Alipay, Qiniu)
- Free quota settings

## Supabase Setup

### 1. Create Supabase Project
1. Go to https://supabase.com and create a new project
2. Save the database password shown during setup

### 2. Configure Authentication
1. Enable Email authentication in Supabase Dashboard → Authentication → Providers
2. Configure email templates for verification (optional)
3. For OTP login, enable "Confirm email" if you want email verification

### 3. Database Connection
Get connection string from: Supabase Dashboard → Settings → Database → Connection string
- Use "Connection URI" for simpler configuration

### 4. Add Configuration
Add credentials to `appsettings.json`:
```json
"Supabase": {
  "Url": "https://your-project.supabase.co",
  "ApiKey": "your-anon-key"
},
"ConnectionStrings": {
  "DefaultConnection": "Host=your-project.supabase.co;Database=postgres;Port=5432;Username=postgres;Password=your-db-password;SSL Mode=Require;Trust Server Certificate=True"
}
```

### 5. Run Migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 6. Supabase SDK v2.0 Usage
```csharp
// Initialize client
var options = new SupabaseOptions { AutoConnectRealtime = false };
var supabase = new Supabase.Client(url, key, options);
await supabase.InitializeAsync();

// Send OTP
await supabase.Auth.SignInWithOtp(new SignInWithOtpOptions { Email = email });

// Verify OTP
var session = await supabase.Auth.VerifyOtp(email, token, OtpType.Email);

// Sign up
var session = await supabase.Auth.SignUp(email, password);

// Sign in with password
var session = await supabase.Auth.SignInWithPassword(email, password);
```
