using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Business.Dashboard;
using System.Text;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Reflection;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Ui.Models;

namespace ServiceBus.Dashboard.Api.Feature.UI
{
	[Route("api/[controller]")]
	[ApiController]
	[AllowAnonymous]
	public class UIController : ControllerBase
	{
		private readonly InfraAppSettingHandler _infraAppSettingHandler;
		private readonly ApiGateway.Infra.NodeControlUnit.NodeControlManager _nodeControlManager;
		private readonly IWebHostEnvironment _env;

		public UIController(InfraAppSettingHandler infraAppSettingHandler, ApiGateway.Infra.NodeControlUnit.NodeControlManager nodeControlManager,
		   IWebHostEnvironment env)
		{
			_infraAppSettingHandler = infraAppSettingHandler;
			_nodeControlManager = nodeControlManager;
			_env = env;
		}

		[HttpPost("getdata")]
		[AllowAnonymous]
		public async Task<JObject> GetData([FromBody] UiRequest uiRequest)
		{
			throw new NotImplementedException();
			//try
			//{
			//    int seperatorIndex = uiRequest.UserPass.IndexOf(':');
			//    var username = uiRequest.UserPass.Substring(0, seperatorIndex);
			//    var password = uiRequest.UserPass.Substring(seperatorIndex + 1);

			//    if (username == "D@$board@pi" && password == "0C613C8D-06CA-4175-B66D-BDD26DA5C5ED")
			//    {
			//        var _zone = Environment.GetEnvironmentVariable("ESB_Zone");
			//        return _infraAppSettingHandler.GetInfraAppSettings(ApiGateway.Core.Business.Constants.DashboardUi, uiRequest.AppVersion, _nodeControlManager.GetNodeKey(NodeType.DashboardUi, QueueExecutorZoneManager.Deserialize(_zone), uiRequest.AppVersion), _env.IsDevelopment());
			//    }
			//    else
			//        throw new Exception("username or password incorrect.");
			//}
			//catch (Exception ex)
			//{
			//    throw new Exception($"get data UI - err:{ex.Message}.");
			//}
		}
	}
}
