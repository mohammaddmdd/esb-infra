namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    //public class AntiXSSUtil : IAntiXSSUtil
    //{
    //    private readonly XssOptions _options;

    //    public AntiXSSUtil(IOptions<XssOptions> options)
    //    {
    //        _options = options?.Value;
    //    }

    //    public bool CheckXssSafe(string value)
    //    {
    //        if (string.IsNullOrWhiteSpace(value))
    //            return true;

    //        value = RemoveLineEndings(value);
    //        value = RemoveDismissChar(value);

    //        string encodedInput = AntiXssEncoder.HtmlEncode(value, false);
    //        return value.Length == encodedInput.Length;
    //    }

    //    public string RemoveLineEndings(string value)
    //    {
    //        if (string.IsNullOrEmpty(value))
    //        {
    //            return value;
    //        }

    //        value = value
    //            .Replace("\n", string.Empty)
    //            .Replace("\r", string.Empty)
    //            .Replace("\t", string.Empty);

    //        return value;
    //    }

    //    public string RemoveDismissChar(string value)
    //    {
    //        if (string.IsNullOrEmpty(value))
    //            return value;

    //        string[] codes = _options?.XssIgnoreHexCodes.Split(',');

    //        foreach (string hex in codes)
    //        {
    //            int valueInt = Convert.ToInt32(hex, 16);
    //            string stringValue = Char.ConvertFromUtf32(valueInt);
    //            value = value.Replace(stringValue, string.Empty);
    //        }
    //        return value;
    //    }
    //}
}