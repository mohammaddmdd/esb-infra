using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.Dashboard.Api.Feature.BusinessRule;

namespace ServiceBus.Dashboard.Api.Feature.History;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class HistoryController
{
    private readonly IHistoryService _historyService;
    private readonly ILogger<BusinessRulesController> _logger;

    public HistoryController(ILogger<BusinessRulesController> logger, IHistoryService historyService)
    {
        _historyService = historyService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GridPageResult<HistoryModel>), StatusCodes.Status200OK)]
    public async Task<GridPageResult<HistoryModel>> GetList([FromQuery] GridRequestModel request, CancellationToken cancellationToken)
    {
        return  await _historyService.GetHistoryListAsync(request, cancellationToken);
    }
}