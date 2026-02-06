using Telerik.DataSource;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Clients
{
    public static class MyToODataString
    {
        //
        // Summary:
        //     Serializes a Telerik component data request to a string suitable for OData v4.
        //
        // Parameters:
        //   request:
        //     the Telerik DataSourceRequest object you get from the component.
        //
        // Returns:
        //     an OData v4 formatted string with the request parameters.
        public static string ToODataString2(this DataSourceRequest request)
        {
            string text = "$count=true";
            text += SerializeFilters(request.Filters);
            text += SerializeSorts(request.Sorts);
            text += SerializeSkip(request);
            if (request.PageSize > 0)
            {
                text += $"&$top={request.PageSize}";
            }

            return EncodeUrl(text);
        }

        private static string SerializeFilters(IList<IFilterDescriptor> filters)
        {
            string text = string.Empty;
            if (filters.Count > 0)
            {
                List<string> list = new List<string>();
                foreach (IFilterDescriptor filter in filters)
                {
                    list.Add(SerializeFilter(filter));
                }

                text = text + "&$filter=(" + string.Join(" and ", list) + ")";
            }

            return text;
        }

        private static string SerializeFilter(IFilterDescriptor filter)
        {
            if (filter is CompositeFilterDescriptor)
            {
                return SerializeCompositeFilter(filter as CompositeFilterDescriptor);
            }

            return SerializeSingleFilter(filter as FilterDescriptor);
        }

        private static string SerializeCompositeFilter(CompositeFilterDescriptor compositeFilter)
        {
            string text = compositeFilter.LogicalOperator.ToString().ToLowerInvariant();
            List<string> list = new List<string>();
            foreach (IFilterDescriptor filterDescriptor in compositeFilter.FilterDescriptors)
            {
                if (((FilterDescriptor)filterDescriptor).Value != null) //TODo this is Added
                    list.Add(SerializeFilter(filterDescriptor));
            }

            return "(" + string.Join(" " + text + " ", list) + ")";
        }

        private static string SerializeSingleFilter(FilterDescriptor filter)
        {
            string result = string.Empty;
            string text = filter.Value?.ToString() ?? string.Empty;
            string memberName = GetMemberName(filter.Member);
            if (filter.Value != null)
            {
                if (filter.MemberType == null || filter.MemberType.Equals(typeof(string)) || filter.MemberType.IsEnum)
                {
                    text = "'" + text.Replace("'", "''") + "'";
                }
                else if (filter.MemberType.Equals(typeof(bool)))
                {
                    text = text.ToLowerInvariant();
                }
                else if (filter.MemberType.Equals(typeof(DateTime)) || filter.MemberType.Equals(typeof(DateTime?)))
                {
                    text = DateTime.SpecifyKind((DateTime)filter.Value, DateTimeKind.Utc).ToString("o");
                }
                else if (filter.MemberType.Equals(typeof(DateTimeOffset)) || filter.MemberType.Equals(typeof(DateTimeOffset?)))
                {
                    text = DateTime.SpecifyKind(((DateTimeOffset)filter.Value).UtcDateTime, DateTimeKind.Utc).ToString("o");
                }
            }

            switch (filter.Operator)
            {
                case FilterOperator.IsLessThan:
                    result = memberName + " lt " + text;
                    break;
                case FilterOperator.IsLessThanOrEqualTo:
                    result = memberName + " le " + text;
                    break;
                case FilterOperator.IsEqualTo:
                    result = memberName + " eq " + text;
                    break;
                case FilterOperator.IsNotEqualTo:
                    result = memberName + " ne " + text;
                    break;
                case FilterOperator.IsGreaterThanOrEqualTo:
                    result = memberName + " ge " + text;
                    break;
                case FilterOperator.IsGreaterThan:
                    result = memberName + " gt " + text;
                    break;
                case FilterOperator.StartsWith:
                    result = "startswith(" + memberName + "," + text + ")";
                    break;
                case FilterOperator.EndsWith:
                    result = "endswith(" + memberName + "," + text + ")";
                    break;
                case FilterOperator.Contains:
                    result = "contains(tolower(" + memberName + ")," + text.ToLower() + ")";
                    break;
                case FilterOperator.IsContainedIn:
                    result = "contains(" + text + ",'" + memberName + "')";
                    break;
                case FilterOperator.DoesNotContain:
                    result = "indexof(" + memberName + "," + text + ") eq -1";
                    break;
                case FilterOperator.IsNull:
                    result = memberName + " eq null";
                    break;
                case FilterOperator.IsNotNull:
                    result = memberName + " ne null";
                    break;
                case FilterOperator.IsEmpty:
                    result = memberName + " eq ''";
                    break;
                case FilterOperator.IsNotEmpty:
                    result = memberName + " ne ''";
                    break;
                case FilterOperator.IsNullOrEmpty:
                    result = "(" + memberName + " eq null or " + memberName + " eq '')";
                    break;
                case FilterOperator.IsNotNullOrEmpty:
                    result = "(" + memberName + " ne null and " + memberName + " ne '')";
                    break;
            }

            return result;
        }

        private static string SerializeSorts(IList<SortDescriptor> sorts)
        {
            string result = string.Empty;
            if (sorts.Count > 0)
            {
                List<string> list = new List<string>();
                foreach (SortDescriptor sort in sorts)
                {
                    string text = sort.SortDirection == ListSortDirection.Ascending ? string.Empty : " desc";
                    string memberName = GetMemberName(sort.Member);
                    list.Add(memberName + text);
                }

                result = "&$orderby=" + string.Join(',', list);
            }

            return result;
        }

        private static string SerializeSkip(DataSourceRequest request)
        {
            string text = string.Empty;
            if (request.Skip != 0)
            {
                text += $"&$skip={Math.Max(request.Skip, 0)}";
            }
            else if (request.Page > 0)
            {
                int num = (request.Page - 1) * request.PageSize;
                text += $"&$skip={num}";
            }

            return text;
        }

        private static string EncodeUrl(string url)
        {
            return url.Replace(" ", "%20").Replace("'", "%27");
        }

        private static string GetMemberName(string member)
        {
            return member.Replace(".", "/");
        }
    }

}
