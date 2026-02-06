using AutoFixture;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Shared.Models
{
    public abstract class BaseModelGenerator<T> where T : class, new()
    {
        #region Fields

        public static T GeneratedObject { get; set; }

        public static IFixture Fixture { get; set; }

        public static List<string> IgnoreNullProperties { get; set; }

        private static List<string> PropertiesPath { get; set; }

        private static string PropertyPath { get; set; }

        private static string PropertyCurrentPath { get; set; }

        private static bool HasNullValueProperty { get; set; }

        public static List<string> NullProperties { get; set; }

        #endregion

        #region Constructor

        static BaseModelGenerator()
        {
            Fixture = new Fixture { RepeatCount = 1 };
            GeneratedObject = Fixture.Build<T>().Create();
            PropertiesPath = new List<string>();
            IgnoreNullProperties = new List<string>();
            NullProperties = new List<string>();
        }

        #endregion

        #region Main Methods

        public static T GetInitializedObject()
        {
            return Fixture.Build<T>().Create();
        }

        public static T GetObject<T>(T model, List<PropertyDetail> propertyDetails = null, bool isSetNull = false, bool hasEsbType = false)
        {
            PropertyCurrentPath = string.Empty;
            return GetEditedObject(model, propertyDetails, isSetNull, hasEsbType);
        }

        public static T GetNullPropertyObject<T>(T model, string propertyFullName)
        {
            PropertyCurrentPath = string.Empty;
            HasNullValueProperty = false;
            GetObjectNullPerProperty(model, propertyFullName);

            return model;
        }

        public static T GetEmptyListPropertyObject<T>(T model, string propertyFullName)
        {
            PropertyCurrentPath = string.Empty;
            HasNullValueProperty = false;
            GetObjectNullPerProperty(model, propertyFullName + "*");

            return model;
        }

        public static List<T> BuildNullPerPropertyObjectsList(List<PropertyDetail> propertyDetails = null, bool isIncludeForEmptyList = true)
        {
            return GetNullPerPropertyObjectList(GetObject(GetInitializedObject(), propertyDetails, false), isIncludeForEmptyList);
        }

        public static List<T> BuildNullPerPropertyObjectsListWithProeprties(List<PropertyDetail> propertyDetails = null)
        {
            return GetNullPerPropertyObjectListWithProperties(GetObject(GetInitializedObject(), propertyDetails, false));
        }

        internal static System.Resources.ResourceManager GetProviderDictionary(string sourceName)
        {
            return new System.Resources.ResourceManager($"Digital.Test.Unit.Shared.Resources.ThirdParty.{sourceName}", Assembly.GetAssembly(typeof(RsCodeResource)));
        }

        public static T BuildCustomizeObject(List<PropertyDetail> propertyDetail, bool isSetNull)
        {
            return GetObject(GetInitializedObject(), propertyDetail, isSetNull, false);
        }

        public static T BuildCustomizeObject(List<PropertyDetail> propertyDetail)
        {
            return GetObject(GetInitializedObject(), propertyDetail, false, false);
        }

        internal static T BuildCustomizeInputObject(List<PropertyDetail> propertyDetail = null, bool hasEsbType = false)
        {
            return GetObject(GetInitializedObject(), propertyDetail, false, hasEsbType);
        }

        public static T PropertyDestructor(T model, string propertyName, string type, object value)
        {
            return GetObject(model, new List<PropertyDetail>
                                    {
                                       new PropertyDetail() { DataType = type , Name = propertyName , Value = value.ToString() }
                                    }, hasEsbType: true);
        }

        #endregion

        #region Private Methods

        private static T GetEditedObject<T>(T model, List<PropertyDetail> propertyDetails = null, bool isSetNull = false, bool hasEsbType = false, bool isNested = false)
        {
            if (model == null) return model;

            var properties = model.GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                var isPrimitiveType = true;
                string currentPath;
                if (isNested)
                    currentPath = PropertyCurrentPath + propertyInfo.Name;
                else
                    currentPath = propertyInfo.Name;

                var propertyValue = propertyInfo.GetValue(model);
                Type propertyType = propertyInfo.PropertyType;
                if (propertyValue is IList)
                {
                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            isPrimitiveType = false;
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetEditedObject(listObject[0], propertyDetails, isSetNull, hasEsbType, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                    else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type itemType = propertyType.GetGenericArguments()[0];
                        if (itemType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            isPrimitiveType = false;
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetEditedObject(listObject[0], propertyDetails, isSetNull, hasEsbType, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    isPrimitiveType = false;
                    PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + ".";

                    var recursiveObject = GetEditedObject(propertyValue, propertyDetails, isSetNull, hasEsbType, true);
                    propertyInfo.SetValue(model, recursiveObject);
                }

                if (isPrimitiveType)
                {
                    if (isSetNull)
                        propertyInfo.SetValue(model, null);

                    if (hasEsbType)
                        SetEsbValue(model, propertyInfo);

                    if (propertyDetails != null && propertyDetails.Any())
                    {
                        foreach (var item in propertyDetails)
                        {
                            if (currentPath == item.Name)
                            {
                                propertyInfo.SetValue(model, GetCastedValue(item.DataType, item.Value));
                                break;
                            }
                        }
                    }
                }
            }

            PropertyCurrentPath = SetCurrentPath(PropertyCurrentPath);
            return model;
        }

        private static List<T> GetNullPerPropertyObjectList<T>(T model, bool isIncludeForEmptyList = false)
        {
            var objectJson = JsonConvert.SerializeObject(model);
            PropertiesPath.Clear();
            SetFullPath(model, isIncludeForEmptyList: isIncludeForEmptyList);
            List<T> objects = new List<T>();
            foreach (var item in PropertiesPath)
            {
                if (IgnoreNullProperties.Any(x => x.Trim() == item.Trim()))
                    continue;

                PropertyCurrentPath = string.Empty;
                HasNullValueProperty = false;
                objects.Add(GetObjectNullPerProperty(model, item));
                model = JsonConvert.DeserializeObject<T>(objectJson);
            }

            return objects;
        }

        private static List<T> GetNullPerPropertyObjectListWithProperties<T>(T model)
        {
            var objectJson = JsonConvert.SerializeObject(model);
            List<T> objects = new List<T>();
            foreach (var item in NullProperties)
            {
                PropertyCurrentPath = string.Empty;
                HasNullValueProperty = false;
                objects.Add(GetObjectNullPerProperty(model, item));
                model = JsonConvert.DeserializeObject<T>(objectJson);
            }

            return objects;
        }

        private static T GetObjectNullPerProperty<T>(T model, string propertyFullName, bool isNested = false)
        {
            if (HasNullValueProperty)
                return model;

            if (model == null || string.IsNullOrWhiteSpace(propertyFullName)) return model;

            var properties = model.GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                string currentPath;
                if (isNested)
                    currentPath = PropertyCurrentPath + propertyInfo.Name;
                else
                    currentPath = propertyInfo.Name;

                var propertyValue = propertyInfo.GetValue(model);
                Type propertyType = propertyInfo.PropertyType;
                if (propertyValue is IList)
                {
                    if (IsPropertyForSetNullValue(model, propertyInfo, propertyFullName, false, currentPath))
                        return model;

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetObjectNullPerProperty(listObject[0], propertyFullName, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                    else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type itemType = propertyType.GetGenericArguments()[0];
                        if (itemType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetObjectNullPerProperty(listObject[0], propertyFullName, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    if (IsPropertyForSetNullValue(model, propertyInfo, propertyFullName, true, currentPath))
                        return model;

                    PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + ".";

                    var recursiveObject = GetObjectNullPerProperty(propertyValue, propertyFullName, true);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                {
                    if (IsPropertyForSetNullValue(model, propertyInfo, propertyFullName, false, currentPath))
                        return model;
                }

                if (HasNullValueProperty)
                {
                    PropertyCurrentPath = SetCurrentPath(PropertyCurrentPath);
                    return model;
                }
            }

            PropertyCurrentPath = SetCurrentPath(PropertyCurrentPath);

            return model;
        }

        private static T SetFullPath<T>(T model, bool isList = false, bool isNested = false, string propertyName = null, bool isIncludeForEmptyList = false)
        {
            if (model == null) return model;

            if (isNested)
            {
                if (isList)
                    PropertyPath += propertyName + "[0].";
                else
                    PropertyPath += propertyName + ".";
            }

            var properties = model.GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                var propertyValue = propertyInfo.GetValue(model);
                Type propertyType = propertyInfo.PropertyType;
                if (propertyValue is IList)
                {
                    if (isIncludeForEmptyList)
                        AddPropertyFullName(isNested, propertyInfo, false, true);
                    AddPropertyFullName(isNested, propertyInfo, false);

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetFullPath(listObject[0], true, true, propertyInfo.Name, isIncludeForEmptyList);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                    else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type itemType = propertyType.GetGenericArguments()[0];
                        if (itemType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetFullPath(listObject[0], true, true, propertyInfo.Name, isIncludeForEmptyList);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    AddPropertyFullName(isNested, propertyInfo, false);

                    var recursiveObject = SetFullPath(propertyValue, false, true, propertyInfo.Name, isIncludeForEmptyList);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                    AddPropertyFullName(isNested, propertyInfo, propertyType.FullName.Contains("System.String") ? true : false);
            }

            PropertyPath = SetCurrentPath(PropertyPath);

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

        private static bool HasESBJsonConverterPattern(string pattern)
        {
            var constValues = GetAllPublicConstantValues<string>(typeof(ValidationAttributeType));
            return constValues.Any(x => pattern.Contains(x));
        }

        private static object GenerateByEsbType(string pattern)
        {
            if (pattern.Contains(ValidationAttributeType.PDate)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd");
            if (pattern.Contains(ValidationAttributeType.PDateTime)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm");
            if (pattern.Contains(ValidationAttributeType.PDateTimeWithSecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss");
            if (pattern.Contains(ValidationAttributeType.PDateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss.fff");

            if (pattern.Contains(ValidationAttributeType.Date)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd");
            if (pattern.Contains(ValidationAttributeType.DateTime)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm");
            if (pattern.Contains(ValidationAttributeType.DateTimeWithSecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss");
            if (pattern.Contains(ValidationAttributeType.DateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss.fff");

            if (pattern.Contains(ValidationAttributeType.NumericString)) return RandomGenerator.StringMaker.GetNumeric(19);

            if (pattern.Contains(ValidationAttributeType.WhiteList))
            {
                pattern = ReplaceStringList(pattern, new List<string> { ValidationAttributeType.WhiteList, "(", ")" }, "");
                return pattern?.Split(",")?.FirstOrDefault();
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
                    if (!string.IsNullOrWhiteSpace(attribute) && HasESBJsonConverterPattern(attribute))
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

        private static string ReplaceStringList(string data, List<string> oldValues, string newValue)
        {
            if (oldValues == null)
                return data;

            foreach (var item in oldValues)
            {
                data = data.Replace(item, newValue);
            }

            return data;
        }

        private static string SetCurrentPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return path;

            path = path.Remove(path.Length - 1);
            var dotLastIndex = path.LastIndexOf('.');
            path = path.Remove(dotLastIndex + 1);

            return path;
        }

        private static bool IsPropertyForSetNullValue<T>(T model, PropertyInfo property, string propertyFullName, bool isObjectType, string currentPath)
        {
            if (currentPath == propertyFullName)
            {
                property.SetValue(model, null);
                HasNullValueProperty = true;
                return true;
            }

            if (currentPath + "WhiteSpace" == propertyFullName)
            {
                property.SetValue(model, " ");
                HasNullValueProperty = true;
                return true;
            }

            if (currentPath + "Empty" == propertyFullName)
            {
                property.SetValue(model, string.Empty);
                HasNullValueProperty = true;
                return true;
            }

            if (!isObjectType)
            {
                if (currentPath + "*" == propertyFullName)
                {
                    if (property.PropertyType.BaseType == typeof(Array))
                    {
                        var elementType = property.PropertyType.GetElementType();
                        var array = Array.CreateInstance(elementType, 0);
                        property.SetValue(model, array);
                        HasNullValueProperty = true;
                        return true;
                    }
                    else
                    {
                        var baseType = typeof(List<>);
                        var genericType = baseType.MakeGenericType(property.PropertyType.GetGenericArguments().First());
                        IList list = (IList)Activator.CreateInstance(genericType);

                        property.SetValue(model, list);
                        HasNullValueProperty = true;
                        return true;
                    }
                }
            }

            return false;
        }

        private static void AddPropertyFullName(bool isNested, PropertyInfo property, bool isString, bool isEmptyList = false)
        {
            var propertyFullName = string.Empty;
            if (isNested)
                propertyFullName = PropertyPath;

            if (isEmptyList)
            {
                PropertiesPath.Add(propertyFullName + property.Name + "*");
                return;
            }

            if (isString)
            {
                PropertiesPath.Add(propertyFullName + property.Name + "WhiteSpace");
                PropertiesPath.Add(propertyFullName + property.Name + "Empty");
            }

            PropertiesPath.Add(propertyFullName + property.Name);
        }

        #endregion

    }
}
