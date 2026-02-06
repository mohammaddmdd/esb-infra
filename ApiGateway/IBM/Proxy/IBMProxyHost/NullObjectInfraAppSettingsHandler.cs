using ServiceBus.ApiGateway.Core.Business.Interfaces;

namespace IBMProxyHost
{
	public class NullObjectInfraAppSettingsHandler : IAppSettingHandler
	{
		public void Update(string appVersion, string ip) { }
	}
}
