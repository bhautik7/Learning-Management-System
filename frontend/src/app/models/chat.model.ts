export interface ChatRequest {
  message: string;
  courseId?: number;
  moduleId?: number;
  context?: string;
}

export interface ChatResponse {
  response: string;
  isSuccess: boolean;
  errorMessage?: string;
}

export interface PracticeQuizRequest {
  numberOfQuestions: number;
}
