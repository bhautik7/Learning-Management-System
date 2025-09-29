# Learning Management System

A web-based Learning Management System built with .NET 8 and Angular 17.

## Features

- User authentication and role-based access (Admin, Trainer, Trainee)
- Course management and enrollment
- Quiz system with scoring
- Certificate generation
- AI-powered chat assistant
- Progress tracking

## Tech Stack

**Backend:**
- .NET 8 Web API
- Entity Framework Core
- SQL Server
- JWT Authentication

**Frontend:**
- Angular 17
- TailwindCSS
- TypeScript

## Setup

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- SQL Server
- OpenAI API Key (for chat functionality)

### Environment Setup
Create a `.env` file in the root directory with your API keys:
```
OPENAI_API_KEY=your-openai-api-key-here
JWT_SECRET=your-jwt-secret-key-here
CONNECTION_STRING=Server=(localdb)\\mssqllocaldb;Database=LMSDb;Trusted_Connection=true;MultipleActiveResultSets=true
API_BASE_URL=http://localhost:5000
```

### Backend Setup
1. Update connection string in `src/LMS.API/appsettings.json`
2. Add OpenAI API key in `appsettings.json`
3. Run the application:
```bash
cd src/LMS.API
dotnet restore
dotnet run
```

### Frontend Setup
```bash
cd frontend
npm install
npm start
```

## Default Users
- Admin: admin@lms.com / admin123
- Trainer: trainer@lms.com / trainer123
- Trainee: alice@lms.com / trainee123

## License
MIT