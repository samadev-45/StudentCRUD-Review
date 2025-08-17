using StudentCRUD.Models;

namespace StudentCRUD.Services
{
    public interface IStudentService
    {
        List<Students> GetAll();
        Students GetById(int id);
        Students Add(Students newStudent);
        bool Update(Students updStudent);
        bool Delete(int id);
    }
}
