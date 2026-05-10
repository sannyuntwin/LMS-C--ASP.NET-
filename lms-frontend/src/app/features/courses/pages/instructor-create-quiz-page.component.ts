import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators, FormArray } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { CreateQuizRequest, CreateQuizQuestionRequest } from '../models/quiz.model';
import { Lesson } from '../models/lesson.model';

@Component({
  selector: 'app-instructor-create-quiz-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    PageHeaderComponent,
    UiCardComponent
  ],
  templateUrl: './instructor-create-quiz-page.component.html',
  styleUrl: './instructor-create-quiz-page.component.scss'
})
export class InstructorCreateQuizPageComponent {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly coursesFacade = inject(CoursesFacadeService);

  lessonId: string | null = null;
  lesson: Lesson | null = null;
  isLoading = true;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  quizForm: FormGroup;
  questionsForm: FormArray;

  constructor() {
    this.quizForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(1000)],
      timeLimitMinutes: [0, [Validators.min(0), Validators.max(180)]],
      passingScore: [70, [Validators.min(0), Validators.max(100)]],
      maxAttempts: [0, [Validators.min(0), Validators.max(10)]],
      isPublished: [false]
    });

    this.questionsForm = this.fb.array([]);

    this.lessonId = this.route.snapshot.paramMap.get('lessonId');
    if (this.lessonId) {
      this.loadLesson();
    }
  }

  loadLesson(): void {
    this.isLoading = true;
    this.coursesFacade.getLessonById('', this.lessonId!).subscribe((result) => {
      this.isLoading = false;
      if (result.success && result.data) {
        this.lesson = result.data;
      } else {
        this.errorMessage = 'Unable to load lesson details.';
      }
    });
  }

  addQuestion(): void {
    const questionForm = this.fb.group({
      questionText: ['', [Validators.required, Validators.maxLength(2000)]],
      questionType: ['MultipleChoice', Validators.required],
      points: [1, [Validators.min(1), Validators.max(10)]],
      order: [this.questionsForm.length + 1],
      options: this.fb.array([
        this.fb.group({
          optionText: ['', Validators.required],
          isCorrect: [false],
          order: [1]
        }),
        this.fb.group({
          optionText: ['', Validators.required],
          isCorrect: [false],
          order: [2]
        })
      ])
    });

    this.questionsForm.push(questionForm);
  }

  removeQuestion(index: number): void {
    this.questionsForm.removeAt(index);
    this.updateQuestionOrders();
  }

  addOption(questionIndex: number): void {
    const questionForm = this.questionsForm.at(questionIndex) as FormGroup;
    const optionsArray = questionForm.get('options') as FormArray;
    
    const optionForm = this.fb.group({
      optionText: ['', Validators.required],
      isCorrect: [false],
      order: [optionsArray.length + 1]
    });

    optionsArray.push(optionForm);
  }

  removeOption(questionIndex: number, optionIndex: number): void {
    const questionForm = this.questionsForm.at(questionIndex) as FormGroup;
    const optionsArray = questionForm.get('options') as FormArray;
    optionsArray.removeAt(optionIndex);
    this.updateOptionOrders(questionIndex);
  }

  private updateQuestionOrders(): void {
    this.questionsForm.controls.forEach((control, index) => {
      control.patchValue({ order: index + 1 });
    });
  }

  private updateOptionOrders(questionIndex: number): void {
    const questionForm = this.questionsForm.at(questionIndex) as FormGroup;
    const optionsArray = questionForm.get('options') as FormArray;
    optionsArray.controls.forEach((control, index) => {
      control.patchValue({ order: index + 1 });
    });
  }

  setCorrectAnswer(questionIndex: number, optionIndex: number): void {
    const questionForm = this.questionsForm.at(questionIndex) as FormGroup;
    const optionsArray = questionForm.get('options') as FormArray;
    
    optionsArray.controls.forEach((control, index) => {
      control.patchValue({ isCorrect: index === optionIndex });
    });
  }

  getQuestionControls(): FormGroup[] {
    return this.questionsForm.controls as FormGroup[];
  }

  getOptionControls(questionIndex: number): FormGroup[] {
    const questionForm = this.questionsForm.at(questionIndex) as FormGroup;
    const optionsArray = questionForm.get('options') as FormArray;
    return optionsArray.controls as FormGroup[];
  }

  isFormValid(): boolean {
    if (this.quizForm.invalid) return false;
    if (this.questionsForm.length === 0) return false;

    return this.questionsForm.controls.every(questionControl => {
      const question = questionControl as FormGroup;
      if (question.invalid) return false;

      const optionsArray = question.get('options') as FormArray;
      if (optionsArray.length < 2) return false;

      const hasCorrectOption = optionsArray.controls.some(optionControl => 
        optionControl.get('isCorrect')?.value === true
      );

      return hasCorrectOption;
    });
  }

  saveQuiz(): void {
    if (!this.isFormValid()) {
      this.errorMessage = 'Please fill in all required fields and ensure each question has at least one correct answer.';
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const quizRequest: CreateQuizRequest = this.quizForm.value;

    this.coursesFacade.createQuiz(this.lessonId!, quizRequest).subscribe((result) => {
      if (result.success && result.data) {
        const quiz = result.data;
        this.saveQuestions(quiz.id);
      } else {
        this.isSaving = false;
        this.errorMessage = result.message || 'Failed to create quiz.';
      }
    });
  }

  private saveQuestions(quizId: string): void {
    const questions = this.questionsForm.value as CreateQuizQuestionRequest[];
    
    // Save questions one by one to maintain order
    let completedQuestions = 0;
    const totalQuestions = questions.length;

    questions.forEach((question, index) => {
      this.coursesFacade.addQuizQuestion(quizId, question).subscribe((result) => {
        completedQuestions++;
        
        if (completedQuestions === totalQuestions) {
          this.isSaving = false;
          this.successMessage = 'Quiz created successfully!';
          
          // Navigate back to lesson detail after a short delay
          setTimeout(() => {
            this.router.navigate(['/courses', this.lesson?.courseId, 'lessons', this.lessonId]);
          }, 2000);
        }
      });
    });
  }

  cancel(): void {
    this.router.navigate(['/courses', this.lesson?.courseId, 'lessons', this.lessonId]);
  }
}
