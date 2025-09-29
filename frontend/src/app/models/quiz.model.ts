export interface Quiz {
  id: number;
  title: string;
  description: string;
  timeLimit: number;
  passingScore: number;
  courseId: number;
  courseTitle: string;
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
  questions: QuizQuestion[];
}

export interface QuizQuestion {
  id: number;
  questionText: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  points: number;
  quizId: number;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateQuiz {
  title: string;
  description: string;
  timeLimit: number;
  passingScore: number;
  questions: CreateQuizQuestion[];
}

export interface CreateQuizQuestion {
  questionText: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string;
  points: number;
}

export interface QuizAttempt {
  id: number;
  userId: number;
  quizId: number;
  quizTitle: string;
  startedAt: string;
  completedAt?: string;
  score: number;
  totalQuestions: number;
  percentage: number;
  isPassed: boolean;
  isCompleted: boolean;
  answers: QuizAnswer[];
}

export interface QuizAnswer {
  id: number;
  questionId: number;
  questionText: string;
  selectedAnswer: string;
  correctAnswer: string;
  isCorrect: boolean;
  points: number;
  answeredAt: string;
}

export interface SubmitQuiz {
  quizId: number;
  answers: QuizAnswerSubmission[];
}

export interface QuizAnswerSubmission {
  questionId: number;
  selectedAnswer: string;
}
