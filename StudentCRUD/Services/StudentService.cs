using Microsoft.AspNetCore.Http.HttpResults;
using StudentCRUD.Models;

namespace StudentCRUD.Services
{
    public class StudentService: IStudentService
    {
        private static List<Students> _students = new List<Students>
        {
            new Students{Id=1, Name = "Alison", Marks = 90},
            new Students{Id = 2, Name ="John", Marks = 89},
            new Students{Id=3, Name="Sai", Marks=80}
        };
        private static int _nextId = 4;
        public List<Students> GetAll() => _students;

        public Students GetById(int id) => _students.FirstOrDefault(p => p.Id == id);

        public Students Add(Students newStudents)
        {
            newStudents.Id = ++_nextId;
            _students.Add(newStudents);
            return newStudents;
        }

        public bool Update(Students updStudents)
        {
            var upd = _students.FirstOrDefault( p => p.Id == updStudents.Id);
            if (upd == null) return false;
            upd.Name = updStudents.Name;
            upd.Marks = updStudents.Marks;
            return true;
        }

        public bool Delete(int id)
        {
            var dele = _students.FirstOrDefault(p => p.Id == id);
            if (dele == null) return false;
            _students.Remove(dele);
            return true;
        }

    }
}
