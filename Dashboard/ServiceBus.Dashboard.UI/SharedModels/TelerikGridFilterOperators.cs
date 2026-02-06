using Telerik.Blazor.Components;
using Telerik.DataSource;

namespace ServiceBus.Dashboard.UI.SharedModels;

internal static class TelerikGridFilterOperators
{
	public static List<FilterListOperator> StringFilterOperators = new()
	{
		new FilterListOperator{ Operator = FilterOperator.Contains, Text = "دارای مقدار"},
		new FilterListOperator{ Operator = FilterOperator.DoesNotContain, Text = "نداشتن مقدار"},
		new FilterListOperator{ Operator = FilterOperator.IsEqualTo, Text = "برابر با"},
		new FilterListOperator{ Operator = FilterOperator.IsNotEqualTo, Text = "برابر نیست با"},
		new FilterListOperator{ Operator = FilterOperator.StartsWith, Text = "شروع می‌شود با"},
		new FilterListOperator{ Operator = FilterOperator.EndsWith, Text = "تمام می‌شود با"},
	};

	public static List<FilterListOperator> NumericFilterOperators = new()
	{
		new FilterListOperator{ Operator = FilterOperator.IsEqualTo, Text = "برابر با"},
		new FilterListOperator{ Operator = FilterOperator.IsLessThan, Text = "کوچکتر از"},
		new FilterListOperator{ Operator = FilterOperator.IsGreaterThan, Text = "بزرگتر از"},
		new FilterListOperator{ Operator = FilterOperator.IsGreaterThanOrEqualTo, Text = "بزرگتر یا مساوی با"},
		new FilterListOperator{ Operator = FilterOperator.IsLessThanOrEqualTo, Text = "کوچکتر یا مساوی با"},
	};
}