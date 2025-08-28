using mongodb_dotnet_8_curd_operation.Models;

namespace mongodb_dotnet_8_curd_operation.IServices
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();
        Employee Get(string id);
        Employee Create(Employee employee);
        void Update(string id, Employee employee);
        void Remove(string id);
    }
}
