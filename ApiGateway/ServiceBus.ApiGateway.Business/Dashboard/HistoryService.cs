using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Core.Business.Entities;
using System.Linq;

namespace ServiceBus.ApiGateway.Business.Dashboard;

public class HistoryService : IHistoryService
{
    private readonly BaseContext _context;
    private readonly ILogger<HistoryService> _logger;
    private readonly IStringLocalizer<ServicesResource> _stringLocalizer;
    private readonly UserManager<User> _userManager;
	private readonly IGridRequestQueryMaker _gridRequestQueryMaker;
	private IQueryable<User> filteredUsersQuery;
	private List<User> _users;
	//private const string _internalUsersDisplayNamePrefix = "sysAdmin";

    public HistoryService(BaseContext context, ILogger<HistoryService> logger,
        IStringLocalizer<ServicesResource> stringLocalizer, UserManager<User> userManager, IGridRequestQueryMaker gridRequestQueryMaker)
    {
        _context = context;
        _logger = logger;
        _stringLocalizer = stringLocalizer;
        _userManager = userManager;
		_gridRequestQueryMaker = gridRequestQueryMaker;
	}

    public async Task<GridPageResult<HistoryModel>> GetHistoryListAsync(GridRequestModel request, CancellationToken cancellationToken = default)
	{
		var historiesQuery = _context.Histories.AsNoTracking();
		//_users = await _userManager.Users.ToListAsync();

		//filteredUsersQuery = _users.AsQueryable();

		foreach (var filter in request.Filters)
		{
			//if (filter.Field.ToLower() == nameof(HistoryModel.UserName).ToLower())
			//{
			//	if (filter.Value.ToUpper().Contains(_internalUsersDisplayNamePrefix.ToUpper()))
			//	{
			//		filteredUsersQuery = filteredUsersQuery.Where(x => IsInternalUser(x));
			//	}
			//	else
			//	{
			//		filteredUsersQuery = _gridRequestQueryMaker.ApplySingleFilter<User>(filteredUsersQuery, filter);

			//		filteredUsersQuery = filteredUsersQuery.Where(x => !IsInternalUser(x));
			//		//var filteredUserIds = filteredUsersQuery.Select(x => x.Id.ToString()).ToList();
			//		historiesQuery = historiesQuery.Where(x => x.AuditDetail.Contains(filter.Value));
			//	}

			//	continue;
			//}

			historiesQuery = _gridRequestQueryMaker.ApplySingleFilter<History>(historiesQuery, filter);
		}

        var totalCount = await historiesQuery.CountAsync(cancellationToken);

		//if (request.SortModel != null && request.SortModel.Field != nameof(HistoryModel.UserName))
		//{
		//	historiesQuery = _gridRequestQueryMaker.ApplySort<History>(historiesQuery, request.SortModel);
		//}

		historiesQuery = _gridRequestQueryMaker.ApplyPagination<History>(historiesQuery, request.Page, request.PageSize);

		var histories = await historiesQuery.AsNoTracking().ToListAsync();

		var joinedQuery = from history in histories.AsQueryable()
						  //join user in filteredUsersQuery on history.UserId equals user.Id.ToString() into historyUsers
						  //from historyUser in historyUsers.DefaultIfEmpty()
						  select new HistoryModel
						  {
							  Id = history.Id,
							  UserId = history.UserId,
							  AuditDetail = history.AuditDetail,
							  Action = history.Action,
							  Date = history.Date,
							  EntityType = history.EntityType,
							  EntityId = history.EntityId,
							  NewData = history.NewData,
							  OldData = history.OldData
						  };

		//List<HistoryModel> data = joinedQuery.ToList();
		//data.ForEach(x => x.UserNameDisplayName = GetUserNameDisplayName(x));

		return new GridPageResult<HistoryModel>()
		{
			TotalCount = totalCount,
			Items = joinedQuery.ToList()
		};
	}

	//private bool IsInternalUser(int? userId, string username)
	//{
	//	if (username.ToUpper() == "ADMIN")
	//		return false;

	//	User curentUserNode = _users.FirstOrDefault(x => x.Id == userId);
	//	User parentUser = null;

	//	while (curentUserNode.ParentUserId != null)
	//	{
	//		parentUser = _users.FirstOrDefault(x => x.Id == curentUserNode.ParentUserId);

	//		if (parentUser.UserName.ToUpper() == "ADMIN")
	//			return false;

	//		curentUserNode = _users.FirstOrDefault(x => x.Id == curentUserNode.ParentUserId);
	//	}

	//	return true;
	//}

	//private bool IsInternalUser(User user)
	//{
	//	return IsInternalUser(user.Id, user.UserName);
	//}

	//private string GetUserNameDisplayName(HistoryModel model)
	//{
	//	return model.UserName;
	//	//return IsInternalUser(model.UserId, model.UserName) ? $"{_internalUsersDisplayNamePrefix}({model.UserId})" : model.UserName;
	//}
}