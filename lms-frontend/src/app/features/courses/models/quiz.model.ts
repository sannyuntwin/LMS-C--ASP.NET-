export interface Quiz {
  id: string;
  lessonId: string;
  title: string;
  description: string;
  timeLimitMinutes: number;
  passingScore: number;
  maxAttempts: number;
  isPublished: boolean;
  createdAt: string;
  updatedAt: string;
  totalQuestions: number;
  totalPoints: number;
  latestAttempt?: QuizAttemptSummary;
  questions?: QuizQuestion[];
}

export interface QuizAttemptSummary {
  id: string;
  percentage: number;
  isPassed: boolean;
  status: string;
  completedAt: string;
}

export interface QuizQuestion {
  id: string;
  quizId: string;
  questionText: string;
  questionType: string;
  points: number;
  order: number;
  options: QuizOption[];
}

export interface QuizOption {
  id: string;
  questionId: string;
  optionText: string;
  order: number;
}

export interface QuizAttempt {
  id: string;
  quizId: string;
  startedAt: string;
  completedAt?: string;
  score: number;
  totalPoints: number;
  percentage: number;
  isPassed: boolean;
  status: string;
  attemptNumber: number;
  answers: QuizAnswer[];
}

export interface QuizAnswer {
  questionId: string;
  questionText: string;
  selectedOptionId?: string;
  selectedOptionText: string;
  textAnswer: string;
  isCorrect: boolean;
  pointsEarned: number;
  pointsPossible: number;
}

export interface QuizResult {
  attemptId: string;
  score: number;
  totalPoints: number;
  percentage: number;
  isPassed: boolean;
  totalQuestions: number;
  correctAnswers: number;
  incorrectAnswers: number;
  completedAt: string;
  answers: QuizAnswer[];
  canRetake: boolean;
  attemptsRemaining: number;
}

export interface CreateQuizRequest {
  title: string;
  description: string;
  timeLimitMinutes: number;
  passingScore: number;
  maxAttempts: number;
  isPublished: boolean;
}

export interface CreateQuizQuestionRequest {
  questionText: string;
  questionType: string;
  points: number;
  order: number;
  options: CreateQuizOptionRequest[];
}

export interface CreateQuizOptionRequest {
  optionText: string;
  isCorrect: boolean;
  order: number;
}

export interface SubmitQuizRequest {
  answers: QuizAnswerRequest[];
}

export interface QuizAnswerRequest {
  questionId: string;
  selectedOptionId?: number;
  textAnswer: string;
}
