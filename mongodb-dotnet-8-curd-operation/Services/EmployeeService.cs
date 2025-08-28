using MongoDB.Driver;
using mongodb_dotnet_8_curd_operation.IServices;
using mongodb_dotnet_8_curd_operation.Models;

namespace mongodb_dotnet_8_curd_operation.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IMongoCollection<Employee> _employees;

        public EmployeeService(IDatabaseSettings settings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(settings.DatabaseName);
            _employees = database.GetCollection<Employee>(settings.EmployeeCollectionName);
        }

        public List<Employee> GetAll()
        {
            return _employees.Find(emp => true).ToList();
        }

        public Employee Get(string id)
        {
            return _employees.Find(emp => emp.Id == id).FirstOrDefault();
        }
        public Employee Create(Employee employee)
        {
            _employees.InsertOne(employee);
            return employee;
        }
        public void Remove(string id)
        {
            _employees.DeleteOne(emp => emp.Id == id);
        }

        public void Update(string id, Employee employee)
        {
            _employees.ReplaceOne(emp => emp.Id == id, employee);
        }
    }
}
