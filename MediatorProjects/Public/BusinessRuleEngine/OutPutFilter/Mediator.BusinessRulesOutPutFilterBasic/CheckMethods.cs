
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    public class CheckMethods
    {
        public static readonly string[] NumericTypes = { "byte", "int", "float", "double", "decimal", "long" };

        public const string DateTimeName = "datetime";
        public const string StringName = "string";
        public const string IntName = "int";
        public const string FloatName = "float";
        public const string DoubleName = "double";
        public const string LongName = "long";
        public const string NumericName = "numeric";
        public const string EqualName = "equal";
        public const string NotEqualName = "notequal";
        public const string LessThanName = "lessthan";
        public const string LessThanOrEqualName = "lessthanorequal";
        public const string GreaterThanName = "greaterthan";
        public const string GreaterThanOrEqualName = "greaterthanorequal";
        public const string InName = "in";
        public const string NotInName = "notin";
        public const string BetweenName = "between";



        public static void DoCheckEqual(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, "==");
        }
        public static void DoCheckNotEqual(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, "!=");
        }

        public static void DoCheckBetween(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            try
            {
                if ((item.Values.Count > 0) && (item.ExpectedValues.Count == 2))
                {
                    foreach (var value in item.Values)
                    {
                        if (!BetweenSingle(item.ExpectedValues, value, type))
                            errorItem.Add(new DeleteItem
                            {
                                Path = item.InputSelectorString,
                                Value = value?.ToString(),
                                DeletePath = item.DeletePath

                            });
                    }

                }
            }
            catch (Exception)
            {
                errorItem.Add(JsonToSafeObject(item.SpecificError));
            }
        }
        internal static void DoCheckGreaterThan(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, ">");
        }

        internal static void DoCheckLessThan(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, "<");
        }
        internal static void DoCheckLessThanOrEqual(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, "<=");
        }
        internal static void DoCheckGreaterThanOrEqual(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            ComparativeMethod(item, errorItem, type, ">=");
        }
        private static void ComparativeMethod(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type, string comparative)
        {
           
            try
            {
                if ((item.Values.Count > 0) && (item.ExpectedValues.Count > 0))
                {
                    foreach (var value in item.Values)
                    {
                        if (!IsValidSingle(item.ExpectedValues[0], value, type, comparative))
                           errorItem.Add(new DeleteItem
                           {
                               Path = item.InputSelectorString,
                               Value= value?.ToString(),
                               DeletePath = item.DeletePath 
                           });
                    }
                }
            }
            catch (Exception)
            {
                errorItem.Add(JsonToSafeObject(item.SpecificError));
            }
        }


        internal static void DoCheckInList(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            try
            {
                foreach (var itemValue in item.Values)
                {
                    if (!item.ExpectedValues.Any(x => x.ToString().Trim() == itemValue.ToString().Trim()))
                    {
                        errorItem.Add(new DeleteItem
                        {
                            Path = item.InputSelectorString,
                            Value = itemValue?.ToString(),
                            DeletePath = item.DeletePath
                        });
                    }
                }
            }
            catch (Exception)
            {
                errorItem.Add(JsonToSafeObject(item.SpecificError));
            }
        }
        internal static void DoCheckNotInList(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem, string type)
        {
            try
            {
                foreach (var itemValue in item.Values)
                {
                    if (item.ExpectedValues.Any(x => x.ToString().Trim() == itemValue.ToString().Trim()))
                    {
                        errorItem.Add(new DeleteItem
                        {
                            Path = item.InputSelectorString,
                            Value = itemValue?.ToString(),
                            DeletePath = item.DeletePath
                        });
                    }
                }
            }
            catch (Exception)
            {
                errorItem.Add(JsonToSafeObject(item.SpecificError));
            }
        }

        private static bool IsValid(string value1, List<object> values, string type, string compare)
        {
            try
            {
                var typeName = NumericTypes.Contains(type) ? NumericName : type;
                switch (typeName)
                {
                    case DateTimeName:
                        var dt = DateTime.Parse(value1);
                        foreach (var item in values)
                            if (!DateTimeCompare(DateTime.Parse(item.ToString()), dt, compare)) return false;
                        break;
                    case NumericName:
                        var dd = decimal.Parse(value1);
                        foreach (var item in values)
                            if (!NumericCompare(decimal.Parse(item.ToString()), dd, compare)) return false;
                        break;
                    case StringName:
                        foreach (var item in values)
                            if (!StringCompare(item.ToString(), value1, compare)) return false;
                        break;
                    default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }

        private static bool IsValidSingle(string value1, object value, string type, string compare)
        {
            try
            {
                var typeName = NumericTypes.Contains(type) ? NumericName : type;
                switch (typeName)
                {
                    case DateTimeName:
                        var dt = DateTime.Parse(value1);
                        if (!DateTimeCompare(DateTime.Parse(value.ToString()), dt, compare)) return false;
                        break;
                    case NumericName:
                        var dd = decimal.Parse(value1);
                        if (!NumericCompare(decimal.Parse(value.ToString()), dd, compare)) return false;
                        break;
                    case StringName:
                        if (!StringCompare(value.ToString(), value1, compare)) return false;
                        break;
                    default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }

        private static bool DateTimeCompare(object value1, object value2, string compare)
        {
            switch (compare)
            {
                case "==":
                    return (DateTime)value1 == (DateTime)value2;
                case "!=":
                    return (DateTime)value1 != (DateTime)value2;
                case "<":
                    return (DateTime)value1 < (DateTime)value2;
                case "<=":
                    return (DateTime)value1 <= (DateTime)value2;
                case ">":
                    return (DateTime)value1 > (DateTime)value2;
                case ">=":
                    return (DateTime)value1 >= (DateTime)value2;
                default:
                    throw new Exception();
            }
            throw new Exception();
        }

        private static bool NumericCompare(object value1, object value2, string compare)
        {
            switch (compare)
            {
                case "==":
                    return (decimal)value1 == (decimal)value2;
                case "!=":
                    return (decimal)value1 != (decimal)value2;
                case "<":
                    return (decimal)value1 < (decimal)value2;
                case "<=":
                    return (decimal)value1 <= (decimal)value2;
                case ">":
                    return (decimal)value1 > (decimal)value2;
                case ">=":
                    return (decimal)value1 >= (decimal)value2;
                default:
                    throw new Exception();
            }
            throw new Exception();
        }

        private static bool StringCompare(object value1, object value2, string compare)
        {
            int comparison = string.Compare((string)value1, (string)value2, comparisonType: StringComparison.Ordinal);
            switch (compare)
            {
                case "==":
                    return (string)value1 == (string)value2;
                case "!=":
                    return (string)value1 != (string)value2;
                case "<":
                    return comparison < 0;
                case "<=":
                    return comparison <= 0;
                case ">":
                    return comparison > 0;
                case ">=":
                    return comparison >= 0;
                default:
                    throw new Exception();
            }
            throw new Exception();
        }

        private static bool Between(List<string> expectedValues, List<object> values, string type)
        {
            try
            {
                var typeName = NumericTypes.Contains(type) ? NumericName : type;
                switch (typeName)
                {
                    case DateTimeName:
                        var dtFirst = DateTime.Parse(expectedValues[0]);
                        var dtSecond = DateTime.Parse(expectedValues[1]);
                        foreach (var item in values)
                        {
                            var dt = DateTime.Parse(item.ToString());
                            if (!(dtFirst <= dt && dt <= dtSecond)) return false;
                        }
                        break;
                    case NumericName:
                        var dFirst = decimal.Parse(expectedValues[0]);
                        var dSecond = decimal.Parse(expectedValues[1]);
                        foreach (var item in values)
                        {
                            var dd = decimal.Parse(item.ToString());
                            if (!(dFirst <= dd && dd <= dSecond)) return false;
                        }
                        break;
                    case StringName:
                        var sFirst = expectedValues[0].ToString();
                        var sSecond = expectedValues[1].ToString();
                        foreach (var item in values)
                        {
                            var ds = item.ToString();
                            int compare0 = string.Compare(sFirst, ds, StringComparison.Ordinal);
                            int compare1 = string.Compare(ds, sSecond, StringComparison.Ordinal);
                            if (!(compare0 <= 0 && compare1 <= 0)) return false;
                        }
                        break;
                    default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }

        private static bool BetweenSingle(List<string> expectedValues, object item, string type)
        {
            try
            {
                var typeName = NumericTypes.Contains(type) ? NumericName : type;
                switch (typeName)
                {
                    case DateTimeName:
                        var dtFirst = DateTime.Parse(expectedValues[0]);
                        var dtSecond = DateTime.Parse(expectedValues[1]);
                        var dt = DateTime.Parse(item.ToString());
                        if (!(dtFirst <= dt && dt <= dtSecond)) return false;
                        break;
                    case NumericName:
                        var dFirst = decimal.Parse(expectedValues[0]);
                        var dSecond = decimal.Parse(expectedValues[1]);
                        var dd = decimal.Parse(item.ToString());
                        if (!(dFirst <= dd && dd <= dSecond)) return false;
                        break;
                    case StringName:
                        var sFirst = expectedValues[0].ToString();
                        var sSecond = expectedValues[1].ToString();
                        var ds = item.ToString();
                        int compare0 = string.Compare(sFirst, ds, StringComparison.Ordinal);
                        int compare1 = string.Compare(ds, sSecond, StringComparison.Ordinal);
                        if (!(compare0 <= 0 && compare1 <= 0)) return false;
                        break;
                    default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }


        public static object JsonToSafeObject(string str)
        {
            try
            {
                return JsonConvert.DeserializeObject<object>(str, new JsonSerializerSettings());
                //return str.JsonDeserialize<object>();
            }
            catch (Exception)
            {
                return str;
            }

        }
    }
}
