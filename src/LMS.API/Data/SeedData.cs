using LMS.API.Models;
using System.Security.Cryptography;
using System.Text;

namespace LMS.API.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(LMSDbContext context)
        {
            if (!context.Users.Any())
            {
                await SeedUsersAsync(context);
                await context.SaveChangesAsync();
            }

            if (!context.Courses.Any())
            {
                await SeedCoursesAsync(context);
                await context.SaveChangesAsync();
            }

            if (!context.CourseModules.Any())
            {
                await SeedCourseModulesAsync(context);
                await context.SaveChangesAsync();
            }

            if (!context.Quizzes.Any())
            {
                await SeedQuizzesAsync(context);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedUsersAsync(LMSDbContext context)
        {
            var users = new List<User>
            {
                new User
                {
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@lms.com",
                    PasswordHash = HashPassword("admin123"),
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    FirstName = "John",
                    LastName = "Trainer",
                    Email = "trainer@lms.com",
                    PasswordHash = HashPassword("trainer123"),
                    Role = UserRole.Trainer,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    FirstName = "Alice",
                    LastName = "Trainee",
                    Email = "alice@lms.com",
                    PasswordHash = HashPassword("trainee123"),
                    Role = UserRole.Trainee,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    FirstName = "Bob",
                    LastName = "Student",
                    Email = "bob@lms.com",
                    PasswordHash = HashPassword("trainee123"),
                    Role = UserRole.Trainee,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            };

            await context.Users.AddRangeAsync(users);
        }

        private static async Task SeedCoursesAsync(LMSDbContext context)
        {
            var trainer = await context.Users.FirstOrDefaultAsync(u => u.Email == "trainer@lms.com");
            if (trainer == null) return;

            var courses = new List<Course>
            {
                new Course
                {
                    Title = "Introduction to Web Development",
                    Description = "Learn the fundamentals of web development including HTML, CSS, and JavaScript. This comprehensive course covers everything from basic markup to responsive design and interactive features.",
                    ThumbnailUrl = "https://images.unsplash.com/photo-1498050108023-c5249f4df085?w=400",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/web-dev-guide.pdf",
                    Duration = 480, // 8 hours
                    TrainerId = trainer.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Course
                {
                    Title = "Advanced React Development",
                    Description = "Master React.js with hooks, context, state management, and advanced patterns. Learn to build scalable, maintainable React applications with modern development practices.",
                    ThumbnailUrl = "https://images.unsplash.com/photo-1633356122544-f134324a6cee?w=400",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/react-guide.pdf",
                    Duration = 600, // 10 hours
                    TrainerId = trainer.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            };

            await context.Courses.AddRangeAsync(courses);
        }

        private static async Task SeedCourseModulesAsync(LMSDbContext context)
        {
            var webDevCourse = await context.Courses.FirstOrDefaultAsync(c => c.Title == "Introduction to Web Development");
            var reactCourse = await context.Courses.FirstOrDefaultAsync(c => c.Title == "Advanced React Development");

            if (webDevCourse == null || reactCourse == null) return;

            var modules = new List<CourseModule>
            {
                // Web Development Course Modules
                new CourseModule
                {
                    Title = "HTML Fundamentals",
                    Content = "Learn the basics of HTML markup, semantic elements, forms, and accessibility. This module covers HTML5 features and best practices for creating well-structured web pages.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/html-fundamentals.pdf",
                    Order = 1,
                    Duration = 120,
                    CourseId = webDevCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "CSS Styling and Layout",
                    Content = "Master CSS fundamentals including selectors, properties, flexbox, grid, and responsive design. Learn to create beautiful and responsive web layouts.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/css-fundamentals.pdf",
                    Order = 2,
                    Duration = 150,
                    CourseId = webDevCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "JavaScript Basics",
                    Content = "Introduction to JavaScript programming including variables, functions, objects, arrays, and DOM manipulation. Learn the core concepts of modern JavaScript.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/javascript-basics.pdf",
                    Order = 3,
                    Duration = 180,
                    CourseId = webDevCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "Building Your First Website",
                    Content = "Put it all together! Create a complete website using HTML, CSS, and JavaScript. Learn about project structure, version control, and deployment.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/first-website.pdf",
                    Order = 4,
                    Duration = 90,
                    CourseId = webDevCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },

                // React Course Modules
                new CourseModule
                {
                    Title = "React Components and JSX",
                    Content = "Learn React fundamentals including components, JSX syntax, props, and state. Understand the component lifecycle and React's virtual DOM.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/react-components.pdf",
                    Order = 1,
                    Duration = 180,
                    CourseId = reactCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "React Hooks and State Management",
                    Content = "Master React hooks including useState, useEffect, useContext, and custom hooks. Learn state management patterns and best practices.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/react-hooks.pdf",
                    Order = 2,
                    Duration = 240,
                    CourseId = reactCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "Advanced React Patterns",
                    Content = "Explore advanced React patterns including render props, higher-order components, compound components, and performance optimization techniques.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/advanced-react.pdf",
                    Order = 3,
                    Duration = 300,
                    CourseId = reactCourse.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new CourseModule
                {
                    Title = "Testing and Deployment",
                    Content = "Learn to test React applications using Jest and React Testing Library. Understand deployment strategies and CI/CD pipelines for React apps.",
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DocumentUrl = "https://example.com/testing-deployment.pdf",
                    Order = 4,
                    Duration = 180,
                    CourseId = reactCourse.Id,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.CourseModules.AddRangeAsync(modules);
        }

        private static async Task SeedQuizzesAsync(LMSDbContext context)
        {
            var webDevCourse = await context.Courses.FirstOrDefaultAsync(c => c.Title == "Introduction to Web Development");
            var reactCourse = await context.Courses.FirstOrDefaultAsync(c => c.Title == "Advanced React Development");

            if (webDevCourse == null || reactCourse == null) return;

            var quizzes = new List<Quiz>
            {
                new Quiz
                {
                    Title = "HTML Fundamentals Quiz",
                    Description = "Test your knowledge of HTML markup, semantic elements, and accessibility features.",
                    TimeLimit = 30,
                    PassingScore = 70,
                    CourseId = webDevCourse.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Quiz
                {
                    Title = "React Components Quiz",
                    Description = "Assess your understanding of React components, JSX, props, and state management.",
                    TimeLimit = 45,
                    PassingScore = 75,
                    CourseId = reactCourse.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            };

            await context.Quizzes.AddRangeAsync(quizzes);

            // Add quiz questions
            var htmlQuiz = quizzes[0];
            var reactQuiz = quizzes[1];

            var questions = new List<QuizQuestion>
            {
                // HTML Quiz Questions
                new QuizQuestion
                {
                    QuestionText = "What does HTML stand for?",
                    OptionA = "Hyper Text Markup Language",
                    OptionB = "High Tech Modern Language",
                    OptionC = "Home Tool Markup Language",
                    OptionD = "Hyperlinks and Text Markup Language",
                    CorrectAnswer = "A",
                    Points = 1,
                    QuizId = htmlQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "Which HTML element is used to define important text?",
                    OptionA = "<important>",
                    OptionB = "<b>",
                    OptionC = "<strong>",
                    OptionD = "<i>",
                    CorrectAnswer = "C",
                    Points = 1,
                    QuizId = htmlQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "What is the correct HTML element for creating a hyperlink?",
                    OptionA = "<link>",
                    OptionB = "<a>",
                    OptionC = "<hyperlink>",
                    OptionD = "<url>",
                    CorrectAnswer = "B",
                    Points = 1,
                    QuizId = htmlQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "Which attribute is used to specify an alternative text for an image?",
                    OptionA = "alt",
                    OptionB = "title",
                    OptionC = "src",
                    OptionD = "href",
                    CorrectAnswer = "A",
                    Points = 1,
                    QuizId = htmlQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "What is the purpose of semantic HTML elements?",
                    OptionA = "To make the code shorter",
                    OptionB = "To provide meaning to the content",
                    OptionC = "To improve performance",
                    OptionD = "To add styling",
                    CorrectAnswer = "B",
                    Points = 1,
                    QuizId = htmlQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },

                // React Quiz Questions
                new QuizQuestion
                {
                    QuestionText = "What is JSX?",
                    OptionA = "A JavaScript extension that allows HTML-like syntax",
                    OptionB = "A new programming language",
                    OptionC = "A CSS framework",
                    OptionD = "A database technology",
                    CorrectAnswer = "A",
                    Points = 1,
                    QuizId = reactQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "Which hook is used to manage state in functional components?",
                    OptionA = "useState",
                    OptionB = "useEffect",
                    OptionC = "useContext",
                    OptionD = "useReducer",
                    CorrectAnswer = "A",
                    Points = 1,
                    QuizId = reactQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "What is the purpose of the useEffect hook?",
                    OptionA = "To manage component state",
                    OptionB = "To perform side effects",
                    OptionC = "To create custom hooks",
                    OptionD = "To optimize performance",
                    CorrectAnswer = "B",
                    Points = 1,
                    QuizId = reactQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "How do you pass data from parent to child components?",
                    OptionA = "Using state",
                    OptionB = "Using props",
                    OptionC = "Using context",
                    OptionD = "Using refs",
                    CorrectAnswer = "B",
                    Points = 1,
                    QuizId = reactQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new QuizQuestion
                {
                    QuestionText = "What is the virtual DOM?",
                    OptionA = "A real DOM element",
                    OptionB = "A JavaScript representation of the DOM",
                    OptionC = "A CSS framework",
                    OptionD = "A database concept",
                    CorrectAnswer = "B",
                    Points = 1,
                    QuizId = reactQuiz.Id,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.QuizQuestions.AddRangeAsync(questions);
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
