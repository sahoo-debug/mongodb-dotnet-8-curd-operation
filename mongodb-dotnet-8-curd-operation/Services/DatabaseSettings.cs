using mongodb_dotnet_8_curd_operation.IServices;

namespace mongodb_dotnet_8_curd_operation.Services
{
    public class DatabaseSettings : IDatabaseSettings
    {
        public string EmployeeCollectionName { get; set; } = String.Empty;
        public string ConnectionString { get; set; } = String.Empty;
        public string DatabaseName { get; set; } = String.Empty;
    }
}
