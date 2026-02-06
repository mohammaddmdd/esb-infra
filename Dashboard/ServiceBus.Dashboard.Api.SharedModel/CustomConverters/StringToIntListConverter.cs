using AutoMapper;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomConverters;

// Safely converts a delimited string to a list of integers
//ToDo : Move to the shared dll as extention method 

public static class NumericListConverter
{
    public static List<int> ConvertStringToIntList(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new List<int>();

        return input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                   .Select(part => int.TryParse(part, out int num) ? num : (int?)null)
                   .Where(num => num.HasValue)
                   .Select(num => num.Value)
                   .ToList();
    }
}

public class StringToIntListAutoMapperConverter : IValueConverter<string, List<int>>
{
    public List<int> Convert(string source, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(source))
            return new List<int>();

        return source.Split(',')
            .Select(x => int.TryParse(x.Trim(), out int num) ? num : 0)
            .ToList();
    }
}
