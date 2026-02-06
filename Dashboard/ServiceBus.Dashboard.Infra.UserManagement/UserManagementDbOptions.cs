namespace ServiceBus.Dashboard.Infra.UserManagement;

public class UserManagementDbOptions
{
    public string[] SkippedProps { get; set; }
    public string[] SkippedEntities { get; set; }
    public string DbType { get; set; }
}