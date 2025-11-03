namespace ExamSystem.Features.Diploma.Dtos
{
    public class CategoryToReturnDto
    {
        public Guid Id { get; set; }               // المعرف الأساسي للـ Diploma
        public string Name { get; set; } = string.Empty;  // اسم الـ Category
        public string Description { get; set; } = string.Empty; // وصف مختصر
        public string IconUrl { get; set; } = string.Empty;     // صورة الايقونة
        public int TotalQuizzes { get; set; }       // عدد الامتحانات المرتبطة
        public int TotalStudents { get; set; }      // عدد الطلاب المسجلين
    }
}

