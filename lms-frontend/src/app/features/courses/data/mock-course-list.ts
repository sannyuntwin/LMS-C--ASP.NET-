import { CourseSummary } from '../models/course-summary.model';

export const MOCK_COURSE_LIST: CourseSummary[] = [
  {
    id: 'c-001',
    code: 'LMS-101',
    title: 'Introduction to LMS Workflows',
    category: 'General',
    status: 'Published',
    lessonCount: 8,
    enrollmentCount: 124
  },
  {
    id: 'c-002',
    code: 'LMS-102',
    title: 'Assessment Design Basics',
    category: 'Assessment',
    status: 'Draft',
    lessonCount: 5,
    enrollmentCount: 0
  },
  {
    id: 'c-003',
    code: 'LMS-201',
    title: 'Instructor Onboarding Toolkit',
    category: 'Instructor',
    status: 'Published',
    lessonCount: 11,
    enrollmentCount: 93
  },
  {
    id: 'c-004',
    code: 'LMS-301',
    title: 'Legacy Curriculum Archive',
    category: 'Compliance',
    status: 'Archived',
    lessonCount: 15,
    enrollmentCount: 12
  }
];
