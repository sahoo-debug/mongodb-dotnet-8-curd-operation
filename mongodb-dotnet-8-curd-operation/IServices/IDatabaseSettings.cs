namespace mongodb_dotnet_8_curd_operation.IServices
{
    public interface IDatabaseSettings
    {
        string EmployeeCollectionName { get; set; }
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
    }
}
