using AutoFixture;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Digital.Test.Unit.Shared.Models
{
    public abstract class BaseModelBuilder
    {
        protected static IFixture Fixture { get; set; }

        public static List<string> PropertiesFullName { get; set; }

        public static string Path { get; set; }

        static BaseModelBuilder()
        {
            Fixture = new Fixture
            {
                RepeatCount = 1
            };
        }

        #region General

        public static T GetFullSuccessInputRequest<T>(T model, List<PropertyDetail> propertyDetails = null)
        {
            return GetObject(model, propertyDetails, hasEsbType: true);
        }

        public static T GetFullSuccessResponse<T>(T model, List<PropertyDetail> propertyDetails = null)
        {
            return GetObject(model, propertyDetails);
        }

        public static T GetFullNullSuccessResponse<T>(T model, List<PropertyDetail> propertyDetails = null)
        {
            return GetObject(model, propertyDetails, true);
        }

        #endregion

        #region Notinou

        public static T GetNotinouFullSuccessResponse<T>(T model)
        {
            return GetObject(model, new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" }
                                    });
        }

        public static T GetNotinouFullNullSuccessResponse<T>(T model)
        {
            return GetObject(model, new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" }
                                    }, true);
        }

        #endregion

        #region Private Methods

        public static T GetObject<T>(T model, List<PropertyDetail> propertyDetails = null, bool isSetNull = false, bool hasEsbType = false)
        {
            if (model == null) return model;

            var objType = model.GetType();
            var properties = objType.GetProperties();

            foreach (var property in properties)
            {
                var propValue = property.GetValue(model);

                if (propValue is IList elems && !property.PropertyType.FullName.Contains("System.String"))
                {
                    Type itemType = property.PropertyType.GetGenericArguments()[0];
                    if (itemType.IsClass)
                    {
                        foreach (var item in elems)
                        {
                            if (propertyDetails != null && propertyDetails.Select(s => s.Name).Any(x => IsChangeable(property, x)))
                                SetValueWithPropertyDetail(model, propertyDetails, property);

                            var listObject = propValue as IList;
                            GetObject(listObject[0], propertyDetails, isSetNull);
                            property.SetValue(model, listObject);
                        }
                    }
                }
                else if (property.PropertyType.Assembly == objType.Assembly)
                {
                    if (propertyDetails != null)
                        ReplaceObjectName(propertyDetails, property.Name, property.PropertyType.Name);

                    if (propertyDetails != null && propertyDetails.Select(s => s.Name).Any(x => IsChangeable(property, x)))
                        SetValueWithPropertyDetail(model, propertyDetails, property);

                    var recObject = GetObject(propValue, propertyDetails, isSetNull);
                    property.SetValue(model, recObject);
                }
                else
                {
                    if (hasEsbType)
                        SetEsbValue(model, property);

                    if (propertyDetails != null && propertyDetails.Select(s => s.Name).Any(x => IsChangeable(property, x)))
                    {
                        foreach (var item in propertyDetails)
                        {
                            string[] splited = null;
                            if (item.Name.Contains('.'))
                            {
                                splited = item.Name.Split('.');
                                if (splited[splited.Length - 1].Contains("[0]"))
                                {
                                    splited[splited.Length - 1] = splited[splited.Length - 1].Replace("[0]", "");
                                }

                                if (splited[splited.Length - 1] == property.Name || splited[splited.Length - 2] == property.ReflectedType?.Name)
                                {
                                    if (!item.IsUsed)
                                    {
                                        property.SetValue(model, GetCastedValue(item.DataType, item.Value));
                                        item.IsUsed = true;
                                        break;
                                    }
                                }
                            }
                            else if (item.Name == property.Name)
                            {
                                if (!item.IsUsed)
                                {
                                    var data = GetCastedValue(item.DataType, item.Value);
                                    property.SetValue(model, data);
                                    item.IsUsed = true;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (isSetNull)
                            property.SetValue(model, null);
                    }
                }
            }
            return model;
        }

        public static T SetFullPath<T>(T model, bool isList = false)
        {
            if (model == null) return model;

            var objType = model.GetType();

            if (isList)
                Path += objType.Name + "[0].";
            else
                Path += objType.Name + ".";

            var properties = objType.GetProperties();

            foreach (var property in properties)
            {
                var propValue = property.GetValue(model);

                if (propValue is IList && !property.PropertyType.FullName.Contains("System.String"))
                {
                    Type itemType = property.PropertyType.GetGenericArguments()[0];
                    if (itemType.IsClass)
                    {
                        var listObject = propValue as IList;
                        SetFullPath(listObject[0], isList: true);
                        property.SetValue(model, listObject);
                    }
                }
                else if (property.PropertyType.Assembly == objType.Assembly)
                {
                    var recObject = SetFullPath(propValue);
                    property.SetValue(model, recObject);
                }
                else
                    PropertiesFullName.Add(Path + property.Name);
            }

            return model;
        }

        private static object GetCastedValue(string dataType, object value)
        {
            if (value == null) return null;

            switch (dataType)
            {
                case ObjectGeneratorDataType.Byte:
                case ObjectGeneratorDataType.NullableByte:
                    return Convert.ToByte(value);

                case ObjectGeneratorDataType.Short:
                case ObjectGeneratorDataType.NullableShort:
                    return Convert.ToInt16(value);

                case ObjectGeneratorDataType.Int:
                case ObjectGeneratorDataType.NullableInt:
                    return Convert.ToInt32(value);

                case ObjectGeneratorDataType.Long:
                case ObjectGeneratorDataType.NullableLong:
                    return Convert.ToInt64(value);

                case ObjectGeneratorDataType.Float:
                case ObjectGeneratorDataType.NullableFloat:
                    return (float)value;

                case ObjectGeneratorDataType.Double:
                case ObjectGeneratorDataType.NullableDouble:
                    return Convert.ToDouble(value);

                case ObjectGeneratorDataType.Decimal:
                case ObjectGeneratorDataType.NullableDecimal:
                    return Convert.ToDecimal(value);

                case ObjectGeneratorDataType.Bool:
                case ObjectGeneratorDataType.NullableBool:
                    return Convert.ToBoolean(value);

                case ObjectGeneratorDataType.Char:
                case ObjectGeneratorDataType.NullableChar:
                    return Convert.ToChar(value);

                case ObjectGeneratorDataType.DateTime:
                case ObjectGeneratorDataType.NullableDateTime:
                    return Convert.ToDateTime(value);

                case ObjectGeneratorDataType.String:
                    return Convert.ToString(value);

                case ObjectGeneratorDataType.ListByte:
                    var byteList = new List<byte>();
                    var byteValues = JsonConvert.DeserializeObject<List<byte>>(value.ToString());
                    byteList.AddRange(from item in byteValues select Convert.ToByte(item));
                    return byteList;

                case ObjectGeneratorDataType.ListShort:
                    var shortList = new List<short>();
                    var shortValues = JsonConvert.DeserializeObject<List<short>>(value.ToString());
                    shortList.AddRange(from item in shortValues select Convert.ToInt16(item));
                    return shortList;

                case ObjectGeneratorDataType.ListInt:
                    var intList = new List<int>();
                    var intValues = JsonConvert.DeserializeObject<List<int>>(value.ToString());
                    intList.AddRange(from item in intValues select Convert.ToInt32(item));
                    return intList;

                case ObjectGeneratorDataType.ListLong:
                    var longList = new List<long>();
                    var longValues = JsonConvert.DeserializeObject<List<long>>(value.ToString());
                    longList.AddRange(from item in longValues select Convert.ToInt64(item));
                    return longList;

                case ObjectGeneratorDataType.ListFloat:
                    var floatList = new List<float>();
                    var floatValues = JsonConvert.DeserializeObject<List<float>>(value.ToString());
                    floatList.AddRange(from item in floatValues select (float)item);
                    return floatList;

                case ObjectGeneratorDataType.ListDouble:
                    var doubleList = new List<double>();
                    var doubleValues = JsonConvert.DeserializeObject<List<double>>(value.ToString());
                    doubleList.AddRange(from item in doubleValues select Convert.ToDouble(item));
                    return doubleList;

                case ObjectGeneratorDataType.ListDecimal:
                    var decimalList = new List<decimal>();
                    var decimalValues = JsonConvert.DeserializeObject<List<decimal>>(value.ToString());
                    decimalList.AddRange(from item in decimalValues select Convert.ToDecimal(item));
                    return decimalList;

                case ObjectGeneratorDataType.ListBool:
                    var boolList = new List<bool>();
                    var boolValues = JsonConvert.DeserializeObject<List<bool>>(value.ToString());
                    boolList.AddRange(from item in boolValues select Convert.ToBoolean(item));
                    return boolList;

                case ObjectGeneratorDataType.ListChar:
                    var charList = new List<char>();
                    var charValues = JsonConvert.DeserializeObject<List<char>>(value.ToString());
                    charList.AddRange(from item in charValues select Convert.ToChar(item));
                    return charList;

                case ObjectGeneratorDataType.ListDateTime:
                    var dateTimeList = new List<DateTime>();
                    var dateTimeValues = JsonConvert.DeserializeObject<List<DateTime>>(value.ToString());
                    dateTimeList.AddRange(from item in dateTimeValues select Convert.ToDateTime(item));
                    return dateTimeList;

                case ObjectGeneratorDataType.ListString:
                    var stringList = new List<string>();
                    var stringValues = JsonConvert.DeserializeObject<List<string>>(value.ToString());
                    stringList.AddRange(from item in stringValues select Convert.ToString(item));
                    return stringList;

                default:
                    return null;
            }

            //"byte" or "byte?" or "Nullable<byte>" or "System.Byte" or "Nullable<System.Byte>" => Convert.ToByte(value),
        }

        private static bool IsChangeable(PropertyInfo propertyInfo, string propertyName)
        {
            if (!propertyName.Contains('.') || propertyName.Contains('.') && propertyName.Contains("[0]"))
            {
                if (propertyName.Contains(propertyInfo.Name))
                    return true;
            }
            else
            {
                var splitedName = propertyName.Split('.');
                var propName = splitedName[splitedName.Length - 1];
                var objName = splitedName[splitedName.Length - 2];

                if (objName.Contains("[0]"))
                {
                    objName = objName.Replace("[0]", "");
                }

                if (propertyInfo.Name == propName && propertyInfo.ReflectedType?.Name == objName)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ReplaceObjectName(List<PropertyDetail> propertyDetails, string propertyName, string propertyTypeName)
        {
            foreach (var item in propertyDetails)
            {
                var splited = item.Name.Split('.');
                if (splited[splited.Length == 1 ? splited.Length - 1 : splited.Length - 2] == propertyName)
                {
                    item.Name = item.Name.Replace(splited[splited.Length - 2], propertyTypeName);
                }
            }
        }

        private static bool HasESBJsonConverterFormat(string format)
        {
            var constValues = GetAllPublicConstantValues<string>(typeof(ValidationAttributeType));
            return constValues.Any(x => format.Contains(x));
        }

        private static object GenerateByEsbType(string format)
        {
            if (format.Contains(ValidationAttributeType.PDate)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd");
            if (format.Contains(ValidationAttributeType.PDateTime)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm");
            if (format.Contains(ValidationAttributeType.PDateTimeWithSecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss");
            if (format.Contains(ValidationAttributeType.PDateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss.fff");

            if (format.Contains(ValidationAttributeType.Date)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd");
            if (format.Contains(ValidationAttributeType.DateTime)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm");
            if (format.Contains(ValidationAttributeType.DateTimeWithSecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss");
            if (format.Contains(ValidationAttributeType.DateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss.fff");

            if (format.Contains(ValidationAttributeType.NumericString)) return RandomGenerator.StringMaker.GetNumeric(19);

            if (format.Contains(ValidationAttributeType.WhiteList))
            {
                format = ReplaceStringList(format, new List<string> { ValidationAttributeType.WhiteList, "(", ")" }, "");
                return format?.Split(",")?.FirstOrDefault();
            }

            if (format.Contains(ValidationAttributeType.Length))
            {
                return RandomGenerator.StringMaker.Get(format.LastIndexOf(':'));
            }

            else
                return null;
        }

        private static void SetEsbValue<T>(T model, PropertyInfo property)
        {
            var customAttributes = property.GetCustomAttributes().ToList();
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute != null && customAttribute is JsonConverterAttribute jsonConverterAttribute)
                {
                    var attribute = Convert.ToString(jsonConverterAttribute.ConverterParameters?.FirstOrDefault());
                    if (!string.IsNullOrWhiteSpace(attribute) && HasESBJsonConverterFormat(attribute))
                    {
                        var value = GenerateByEsbType(attribute);
                        property.SetValue(model, value);
                    }
                }
            }
        }

        private static List<T> GetAllPublicConstantValues<T>(Type type)
        {
            return type
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(fi => fi.IsLiteral && !fi.IsInitOnly && fi.FieldType == typeof(T))
                .Select(x => (T)x.GetRawConstantValue())
                .ToList();
        }

        public static string ReplaceStringList(string data, List<string> oldValues, string newValue)
        {
            if (oldValues == null)
                return data;

            foreach (var item in oldValues)
            {
                data = data.Replace(item, newValue);
            }

            return data;
        }

        //public static long GetValidLength(string format)
        //{
        //    if (string.IsNullOrWhiteSpace(format))
        //        return 0;

        //    format = format.Trim();

        //    var firstIndex = format.IndexOf('(');
        //    var secondIndex = format.IndexOf(')');
        //    var lengthBounded = format.Substring(firstIndex, secondIndex);
        //    var lengthes = format.Split(':');

        //    var fromLength = long.TryParse(lengthes[0], out var _fromLength) ? :

        //    return RandomGenerator.LongMaker.Get(0, 0);
        //}

        private static void SetValueWithPropertyDetail<T>(T model, List<PropertyDetail> propertyDetails, PropertyInfo property)
        {
            foreach (var item in propertyDetails)
            {
                string[] splited = null;
                if (item.Name.Contains('.'))
                {
                    splited = item.Name.Split('.');
                    if (splited[splited.Length - 1].Contains("[0]"))
                    {
                        splited[splited.Length - 1] = splited[splited.Length - 1].Replace("[0]", "");
                    }

                    if (splited[splited.Length - 1] == property.Name || splited[splited.Length - 2] == property.ReflectedType?.Name)
                    {
                        if (!item.IsUsed)
                        {
                            property.SetValue(model, GetCastedValue(item.DataType, item.Value));
                            item.IsUsed = true;
                            break;
                        }
                    }
                }
                else if (item.Name == property.Name)
                {
                    if (!item.IsUsed)
                    {
                        var data = GetCastedValue(item.DataType, item.Value);
                        property.SetValue(model, data);
                        item.IsUsed = true;
                        break;
                    }
                }
            }
        }

        #endregion
    }
}