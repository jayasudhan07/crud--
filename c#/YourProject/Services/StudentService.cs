using YourProject.Models;

namespace YourProject.Services
{
    public class StudentService
    {
        private readonly List<Student> students = new();
        private readonly object syncRoot = new();
        private int nextId = 1;

        public StudentService()
        {
            Create(new Student { Name = "Alice" });
            Create(new Student { Name = "Bob" });
        }

        public List<Student> GetAll()
        {
            lock (syncRoot)
            {
                return students.Select(student => new Student
                {
                    Id = student.Id,
                    Name = student.Name
                }).ToList();
            }
        }

        public Student? GetById(int id)
        {
            lock (syncRoot)
            {
                return students.FirstOrDefault(student => student.Id == id);
            }
        }

        public Student Create(Student student)
        {
            lock (syncRoot)
            {
                var createdStudent = new Student
                {
                    Id = nextId++,
                    Name = student.Name.Trim()
                };

                students.Add(createdStudent);
                return createdStudent;
            }
        }

        public Student? Update(int id, Student updatedStudent)
        {
            lock (syncRoot)
            {
                var student = students.FirstOrDefault(existing => existing.Id == id);
                if (student == null)
                {
                    return null;
                }

                student.Name = updatedStudent.Name.Trim();
                return student;
            }
        }

        public bool Delete(int id)
        {
            lock (syncRoot)
            {
                var student = students.FirstOrDefault(existing => existing.Id == id);
                if (student == null)
                {
                    return false;
                }

                students.Remove(student);
                return true;
            }
        }
    }
}