# Contributing to LMS

Thank you for your interest in contributing to the Learning Management System! This document provides guidelines and information for contributors.

## Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/your-username/LMS.git`
3. Create a feature branch: `git checkout -b feature/your-feature-name`
4. Make your changes and commit them
5. Push to your fork: `git push origin feature/your-feature-name`
6. Create a Pull Request

## Development Setup

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- SQL Server
- Angular CLI

### Backend Setup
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

## Code Style

- Follow C# naming conventions for backend code
- Use TypeScript best practices for frontend code
- Add meaningful comments for complex logic
- Include unit tests for new features

## Pull Request Guidelines

- Provide a clear description of your changes
- Include screenshots for UI changes
- Ensure all tests pass
- Update documentation if needed

## Issues

When creating issues, please:
- Use the issue template
- Provide clear steps to reproduce bugs
- Include environment details
- Add relevant labels

## License

By contributing, you agree that your contributions will be licensed under the MIT License.
