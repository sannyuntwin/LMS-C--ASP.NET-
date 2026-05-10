import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { interval, Subscription } from 'rxjs';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { Quiz, QuizAttempt, QuizResult, SubmitQuizRequest, QuizAnswerRequest } from '../models/quiz.model';
import { Lesson } from '../models/lesson.model';

@Component({
  selector: 'app-student-quiz-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    PageHeaderComponent,
    UiCardComponent
  ],
  templateUrl: './student-quiz-page.component.html',
  styleUrl: './student-quiz-page.component.scss'
})
export class StudentQuizPageComponent implements OnInit, OnDestroy {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly coursesFacade = inject(CoursesFacadeService);

  lessonId: string | null = null;
  lesson: Lesson | null = null;
  quiz: Quiz | null = null;
  attempt: QuizAttempt | null = null;
  quizResult: QuizResult | null = null;

  isLoading = true;
  isStarting = false;
  isSubmitting = false;
  errorMessage = '';
  timeRemaining = 0;
  timerSubscription: Subscription | null = null;

  quizForm: FormGroup;

  constructor() {
    this.quizForm = this.fb.group({
      answers: this.fb.array([])
    });

    this.lessonId = this.route.snapshot.paramMap.get('lessonId');
  }

  ngOnInit(): void {
    if (this.lessonId) {
      this.loadLessonAndQuiz();
    }
  }

  ngOnDestroy(): void {
    this.stopTimer();
  }

  loadLessonAndQuiz(): void {
    this.isLoading = true;
    
    // Load lesson details
    this.coursesFacade.getLessonById('', this.lessonId!).subscribe((lessonResult) => {
      if (lessonResult.success && lessonResult.data) {
        this.lesson = lessonResult.data;
      }
    });

    // Load quiz
    this.coursesFacade.getQuizForStudent(this.lessonId!).subscribe((quizResult) => {
      this.isLoading = false;
      
      if (quizResult.success && quizResult.data) {
        this.quiz = quizResult.data;
        this.initializeQuizForm();
      } else {
        this.errorMessage = quizResult.message || 'No quiz available for this lesson.';
      }
    });
  }

  private initializeQuizForm(): void {
    if (!this.quiz || !this.quiz.questions) return;

    const answersArray = this.quizForm.get('answers') as FormArray;
    answersArray.clear();

    this.quiz.questions.forEach((question, index) => {
      const answerGroup = this.fb.group({
        questionId: [question.id],
        selectedOptionId: [null],
        textAnswer: ['']
      });
      answersArray.push(answerGroup);
    });
  }

  startQuiz(): void {
    if (!this.quiz) return;

    this.isStarting = true;
    this.errorMessage = '';

    this.coursesFacade.startQuiz(this.quiz.id).subscribe((result) => {
      this.isStarting = false;
      
      if (result.success && result.data) {
        this.attempt = result.data;
        this.startTimer();
      } else {
        this.errorMessage = result.message || 'Failed to start quiz.';
      }
    });
  }

  private startTimer(): void {
    if (!this.quiz || !this.attempt) return;
    
    if (this.quiz.timeLimitMinutes > 0) {
      const timeLimitSeconds = this.quiz.timeLimitMinutes * 60;
      const elapsedSeconds = Math.floor((Date.now() - new Date(this.attempt.startedAt).getTime()) / 1000);
      this.timeRemaining = Math.max(0, timeLimitSeconds - elapsedSeconds);

      this.timerSubscription = interval(1000).subscribe(() => {
        this.timeRemaining--;
        if (this.timeRemaining <= 0) {
          this.stopTimer();
          this.submitQuiz(); // Auto-submit when time expires
        }
      });
    }
  }

  private stopTimer(): void {
    if (this.timerSubscription) {
      this.timerSubscription.unsubscribe();
      this.timerSubscription = null;
    }
  }

  getAnswerControls(): FormGroup[] {
    const answersArray = this.quizForm.get('answers') as FormArray;
    return answersArray.controls as FormGroup[];
  }

  selectOption(questionIndex: number, optionId: string): void {
    const answersArray = this.quizForm.get('answers') as FormArray;
    const answerGroup = answersArray.at(questionIndex) as FormGroup;
    answerGroup.patchValue({ selectedOptionId: parseInt(optionId) });
  }

  isOptionSelected(questionIndex: number, optionId: number): boolean {
    const answersArray = this.quizForm.get('answers') as FormArray;
    const answerGroup = answersArray.at(questionIndex) as FormGroup;
    return answerGroup.get('selectedOptionId')?.value === optionId;
  }

  getSelectedOptionClass(questionIndex: number, optionId: number): string {
    const isSelected = this.isOptionSelected(questionIndex, optionId);
    return isSelected ? 'selected' : '';
  }

  formatTime(seconds: number): string {
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = seconds % 60;
    return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`;
  }

  getTimeClass(): string {
    if (this.timeRemaining <= 60) return 'critical';
    if (this.timeRemaining <= 300) return 'warning';
    return '';
  }

  canSubmit(): boolean {
    if (!this.quiz || !this.attempt) return false;
    
    const answersArray = this.quizForm.get('answers') as FormArray;
    return answersArray.controls.every(control => {
      const answerGroup = control as FormGroup;
      return answerGroup.get('selectedOptionId')?.value !== null;
    });
  }

  submitQuiz(): void {
    if (!this.canSubmit()) {
      this.errorMessage = 'Please answer all questions before submitting.';
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';
    this.stopTimer();

    const answersArray = this.quizForm.get('answers') as FormArray;
    const answers = answersArray.value.map((answer: any) => ({
      questionId: answer.questionId,
      selectedOptionId: answer.selectedOptionId,
      textAnswer: answer.textAnswer
    } as QuizAnswerRequest));

    const submitRequest: SubmitQuizRequest = { answers };

    this.coursesFacade.submitQuiz(this.quiz!.id, submitRequest).subscribe((result) => {
      this.isSubmitting = false;
      
      if (result.success && result.data) {
        this.quizResult = result.data;
      } else {
        this.errorMessage = result.message || 'Failed to submit quiz.';
      }
    });
  }

  navigateToLesson(): void {
    this.router.navigate(['/courses', this.lesson?.courseId, 'lessons', this.lessonId]);
  }

  viewResults(): void {
    if (this.quizResult) {
      // Navigate to results page or show results modal
      // For now, we'll just show the results in the same component
    }
  }

  retakeQuiz(): void {
    this.quizResult = null;
    this.attempt = null;
    this.timeRemaining = 0;
    this.initializeQuizForm();
    this.startQuiz();
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }
}
