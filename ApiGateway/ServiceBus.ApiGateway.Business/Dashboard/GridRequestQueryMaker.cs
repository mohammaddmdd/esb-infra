using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using System.Linq.Expressions;
using System.Numerics;
using System.Reflection;

namespace ServiceBus.ApiGateway.Business.Dashboard;

public class GridRequestQueryMaker : IGridRequestQueryMaker
{
	public IQueryable<TEntity> ApplyAll<TEntity>(IQueryable<TEntity> currentQuery, GridRequestModel request)
	{
		currentQuery = ApplyAllFilters(currentQuery, request.Filters);
		currentQuery = ApplySort(currentQuery, request.SortModel);
		currentQuery = ApplyPagination(currentQuery, request.Page, request.PageSize);

		return currentQuery;
	}

	public IQueryable<TEntity> ApplyAllFilters<TEntity>(IQueryable<TEntity> currentQuery, List<GridRequestFilterModel> Filters)
	{
		if (!Filters.Any())
			return currentQuery;

		foreach (var filter in Filters)
		{
			currentQuery = ApplySingleFilter<TEntity>(currentQuery, filter);
		}

		return currentQuery;
	}

	public IQueryable<TEntity> ApplySingleFilter<TEntity>(IQueryable<TEntity> currentQuery, GridRequestFilterModel filter)
	{
		if (string.IsNullOrWhiteSpace(filter.Field) || string.IsNullOrWhiteSpace(filter.Value))
		{
			return currentQuery;
		}

		return currentQuery.Where(GetFilterExpression<TEntity>(filter));
	}

	public IQueryable<TEntity> ApplySort<TEntity>(IQueryable<TEntity> currentQuery, GridRequestSortModel sortModel)
	{
		if (sortModel == null || string.IsNullOrWhiteSpace(sortModel.Field))
		{
			return currentQuery;
		}

		if (sortModel.Direction == GridSortDirection.Ascending)
		{
			if (sortModel.IsDefinite)
			{
				currentQuery = currentQuery
					.OrderBy(GetSortExpression<TEntity>(sortModel.Field))
					.ThenBy(GetSortExpression<TEntity>("Id"));
			}
			else
			{
				currentQuery = currentQuery.OrderBy(GetSortExpression<TEntity>(sortModel.Field));
			}
		}
		else
		{
			if (sortModel.IsDefinite)
			{
				currentQuery = currentQuery
					.OrderByDescending(GetSortExpression<TEntity>(sortModel.Field))
					.ThenByDescending(GetSortExpression<TEntity>("Id"));
			}
			else
			{
				currentQuery = currentQuery.OrderByDescending(GetSortExpression<TEntity>(sortModel.Field));
			}
		}

		return currentQuery;
	}

	public IQueryable<TEntity> ApplyPagination<TEntity>(IQueryable<TEntity> currentQuery, uint page, uint pageSize)
	{
		return currentQuery.Skip((int)(pageSize * (page - 1))).Take((int)pageSize);
	}

    private Expression<Func<TEntity, bool>> GetFilterExpression<TEntity>(GridRequestFilterModel filter)
	{
		var parameter = Expression.Parameter(typeof(TEntity), "x");

		var property = Expression.PropertyOrField(parameter, filter.Field);

		var targetType = property.Type;

		ValidateFilter(filter, targetType);

		if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
			targetType = Nullable.GetUnderlyingType(targetType);

		var constExpression = Expression.Constant(Convert.ChangeType(filter.Value, targetType), property.Type);
		Expression filterExpression = null;

		MethodInfo toLowerMethod = null;
		MethodCallExpression lowerProperty = null;
		ConstantExpression lowerValue = null;

		if (targetType == typeof(string))
		{
			toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes);
			lowerProperty = Expression.Call(property, toLowerMethod);
			lowerValue = Expression.Constant(filter.Value.ToLower(), typeof(string));
		}

		switch (filter.Operator)
		{
			case GridFilterOperator.Contains:
				filterExpression = Expression.Call(lowerProperty, "Contains", null, lowerValue);
				break;
			case GridFilterOperator.IsEqualTo:
				filterExpression = Expression.Equal(property, constExpression);
				break;
			case GridFilterOperator.IsNotEqualTo:
				filterExpression = Expression.NotEqual(property, constExpression);
				break;
			case GridFilterOperator.IsGreaterThan:
				filterExpression = Expression.GreaterThan(property, constExpression);
				break;
			case GridFilterOperator.IsGreaterThanOrEqualTo:
				filterExpression = Expression.GreaterThanOrEqual(property, constExpression);
				break;
			case GridFilterOperator.IsLessThan:
				filterExpression = Expression.LessThan(property, constExpression);
				break;
			case GridFilterOperator.IsLessThanOrEqualTo:
				filterExpression = Expression.LessThanOrEqual(property, constExpression);
				break;
			case GridFilterOperator.StartsWith:
				filterExpression = Expression.Call(lowerProperty, "StartsWith", null, lowerValue);
				break;
			case GridFilterOperator.DoesNotContain:
				filterExpression = Expression.Call(lowerProperty, "Contains", null, lowerValue);
				filterExpression = Expression.Not(filterExpression);
				break;
			case GridFilterOperator.EndsWith:
				filterExpression = Expression.Call(lowerProperty, "EndsWith", null, lowerValue);
				break;
			default:
				throw new InvalidOperationException();
		}
		return Expression.Lambda<Func<TEntity, bool>>(filterExpression, parameter);
	}

	private Expression<Func<TEntity, object>> GetSortExpression<TEntity>(string sortField)
	{
		var parameter = Expression.Parameter(typeof(TEntity), "x");

		var property = Expression.PropertyOrField(parameter, sortField);

		var targetType = property.Type;

		var conversion = Expression.Convert(property, typeof(object));

		return Expression.Lambda<Func<TEntity, object>>(conversion, parameter);
	}

	private void ValidateFilter(GridRequestFilterModel filter, Type fieldType)
	{
		if (fieldType == typeof(string) && !OperatorSupportsStrings(filter.Operator))
			throw new InvalidOperationException($"the field {filter.Field} is a string type and doesn't support the selected operator {filter.Operator}.");

		if (IsNumeric(fieldType) && (!IsNumeric(filter.Value) || !OperatorSupportsNumbersOrDates(filter.Operator)))
			throw new InvalidOperationException($"the field {filter.Field} is a numeric type and doesn't support the selected operator {filter.Operator}.");

		if (IsDateTime(fieldType) && (!IsDateTime(filter.Value) || !OperatorSupportsNumbersOrDates(filter.Operator)))
			throw new InvalidOperationException($"the field {filter.Field} is a date type and doesn't support the selected operator {filter.Operator}.");

		if (IsBoolean(fieldType) && (!IsBoolean(filter.Value) || !OperatorSupportsBooleans(filter.Operator)))
			throw new InvalidOperationException($"the field {filter.Field} is a boolean type and doesn't support the selected operator {filter.Operator}.");
	}

	private bool OperatorSupportsNumbersOrDates(GridFilterOperator theOperator)
	{
		return theOperator is
			GridFilterOperator.IsEqualTo
			or GridFilterOperator.IsNotEqualTo
			or GridFilterOperator.IsGreaterThan
			or GridFilterOperator.IsGreaterThanOrEqualTo
			or GridFilterOperator.IsLessThan
			or GridFilterOperator.IsLessThanOrEqualTo;
	}

	private bool OperatorSupportsStrings(GridFilterOperator theOperator)
	{
		return theOperator is
			GridFilterOperator.Contains
			or GridFilterOperator.DoesNotContain
			or GridFilterOperator.EndsWith
			or GridFilterOperator.IsEqualTo
			or GridFilterOperator.IsNotEqualTo
			or GridFilterOperator.StartsWith;
	}

	private bool OperatorSupportsBooleans(GridFilterOperator theOperator)
	{
		return theOperator is
			GridFilterOperator.IsEqualTo
			or GridFilterOperator.IsNotEqualTo;
	}

	private static bool IsNumeric(object value)
	{
		if (value == null)
			return true;

		var type = value.GetType();

		if (value is string str && double.TryParse(str, out _))
			return true;

		foreach (var iface in type.GetInterfaces())
		{
			if (iface.IsGenericType && iface.GetGenericTypeDefinition() == typeof(INumberBase<>))
				return true;
		}

		return false;
	}

	private static bool IsNumeric(Type type)
	{
		if (type == null)
			return true;

		foreach (var iface in type.GetInterfaces())
		{
			if (iface.IsGenericType && iface.GetGenericTypeDefinition() == typeof(INumberBase<>))
				return true;
		}

		return false;
	}

	private static bool IsDateTime(object value)
	{
		if (value == null)
			return true;

		if (value is string str && DateTime.TryParse(str, out _))
			return true;

		var type = value.GetType();

		if (type == typeof(DateTime) || type == typeof(DateOnly))
			return true;

		return false;
	}

	private static bool IsDateTime(Type type)
	{
		if (type == null)
			return true;

		if (type == typeof(DateTime) || type == typeof(DateOnly))
			return true;

		return false;
	}

	private static bool IsBoolean(object value)
	{
		if (value == null)
			return true;

		if (value is string str && bool.TryParse(str, out _))
			return true;

		var type = value.GetType();

		if (type == typeof(bool))
			return true;

		return false;
	}

	private static bool IsBoolean(Type type)
	{
		if (type == null)
			return true;

		return type == typeof(bool);
	}
}