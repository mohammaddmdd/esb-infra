namespace ServiceBus.ApiGateway.Infra.NodeControlUnit;

public class NodeControlUnitConfiguration
{
	public int AnalyticsLogInterval { get; set; }
	public bool AnalyticsLogEnabled { get; set; }
	public int NodeCommandMessageTTL { get; set; }
	public int NodeCommandMessageTimeout { get; set; }
	public string WebServerSiteName { get; set; }
	public string ServerUsername { get; set; }
	public string ServerPassword { get; set; }
	public bool HealthCheckConsumersEnabled { get; set; }
	public int HealthCheckConsumersInterval { get; set; }
	public int HealthCheckConsumersStartAfter { get; set; }

	public void Set(NodeControlUnitConfiguration nodeControlUnit)
	{
		AnalyticsLogInterval = nodeControlUnit.AnalyticsLogInterval;
		AnalyticsLogEnabled = nodeControlUnit.AnalyticsLogEnabled;
		NodeCommandMessageTTL = nodeControlUnit.NodeCommandMessageTTL;
		NodeCommandMessageTimeout = nodeControlUnit.NodeCommandMessageTimeout;
		WebServerSiteName = nodeControlUnit.WebServerSiteName;
		ServerUsername = nodeControlUnit.ServerUsername;
		ServerPassword = nodeControlUnit.ServerPassword;
		HealthCheckConsumersEnabled = nodeControlUnit.HealthCheckConsumersEnabled;
		HealthCheckConsumersInterval = nodeControlUnit.HealthCheckConsumersInterval;
		HealthCheckConsumersStartAfter = nodeControlUnit.HealthCheckConsumersStartAfter;

	}
}
