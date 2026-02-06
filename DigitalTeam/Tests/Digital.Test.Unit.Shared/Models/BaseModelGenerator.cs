using AutoFixture;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Resources;
using Fare;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Digital.Test.Unit.Shared.Models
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

        public static List<PropertyESBValidation> ValidationProperties { get; set; }

        private static bool HasExceptionValueProperty { get; set; }

        #endregion

        #region Constructor

        static BaseModelGenerator()
        {
            Fixture = new Fixture { RepeatCount = 1 };
            GeneratedObject = Fixture.Build<T>().Create();
            PropertiesPath = new List<string>();
            IgnoreNullProperties = new List<string>();
            NullProperties = new List<string>();
            ValidationProperties = new List<PropertyESBValidation>();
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

        public static List<InputTest> BuildInputObjectsWithExceptionValues(List<PropertyDetail> propertyDetails = null)
        {
            return GetInputObjectsHasExceptionProperty(GetObject(GetInitializedObject(), propertyDetails, false));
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
                if (IgnoreNullProperties.Any(x => x.Trim() == item.Trim()) ||
                    IgnoreNullProperties.Any(x => x.Trim() + "Empty" == item.Trim()) ||
                    IgnoreNullProperties.Any(x => x.Trim() + "WhiteSpace" == item.Trim()) ||
                    IgnoreNullProperties.Any(x => x.Trim() + "*" == item.Trim()))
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
                objects.Add(GetObjectNullPerProperty(model, item, out NullPerPropertyConditionalTypes? nullPerPropertyConditionalType));

                if (nullPerPropertyConditionalType != null && nullPerPropertyConditionalType == NullPerPropertyConditionalTypes.String)
                {
                    HasNullValueProperty = false;
                    objects.Add(GetObjectNullPerProperty(JsonConvert.DeserializeObject<T>(objectJson), item + "Empty"));

                    HasNullValueProperty = false;
                    objects.Add(GetObjectNullPerProperty(JsonConvert.DeserializeObject<T>(objectJson), item + "WhiteSpace"));
                }
                else if (nullPerPropertyConditionalType != null && nullPerPropertyConditionalType == NullPerPropertyConditionalTypes.List)
                {
                    HasNullValueProperty = false;
                    objects.Add(GetObjectNullPerProperty(JsonConvert.DeserializeObject<T>(objectJson), item + "*"));
                }

                nullPerPropertyConditionalType = null;
                model = JsonConvert.DeserializeObject<T>(objectJson);
            }

            return objects;
        }

        private static T GetObjectNullPerProperty<T>(T model, string propertyFullName, bool isNested = false)
        {
            return GetObjectNullPerProperty(model, propertyFullName, out _, isNested);
        }

        private static T GetObjectNullPerProperty<T>(T model, string propertyFullName, out NullPerPropertyConditionalTypes? nullPerPropertyConditionalType, bool isNested = false)
        {
            nullPerPropertyConditionalType = null;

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
                    {
                        nullPerPropertyConditionalType = NullPerPropertyConditionalTypes.List;
                        return model;
                    }

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetObjectNullPerProperty(listObject[0], propertyFullName, out nullPerPropertyConditionalType, true);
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
                            GetObjectNullPerProperty(listObject[0], propertyFullName, out nullPerPropertyConditionalType, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    if (IsPropertyForSetNullValue(model, propertyInfo, propertyFullName, true, currentPath))
                        return model;

                    PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + ".";

                    var recursiveObject = GetObjectNullPerProperty(propertyValue, propertyFullName, out nullPerPropertyConditionalType, true);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                {
                    if (IsPropertyForSetNullValue(model, propertyInfo, propertyFullName, false, currentPath))
                    {
                        if (propertyType.FullName == "System.String")
                        {
                            nullPerPropertyConditionalType = NullPerPropertyConditionalTypes.String;
                        }
                        return model;
                    }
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

        private static object GenerateByEsbType(object value, string pattern, Type type)
        {
            if (pattern.Contains(ValidationAttributeType.PDate)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd");
            if (pattern.Contains(ValidationAttributeType.PDateTime)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm");
            if (pattern.Contains(ValidationAttributeType.PDateTimeWithSecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss");
            if (pattern.Contains(ValidationAttributeType.PDateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss.fff");

            if (pattern.Contains(ValidationAttributeType.Date)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd");
            if (pattern.Contains(ValidationAttributeType.DateTime)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm");
            if (pattern.Contains(ValidationAttributeType.DateTimeWithSecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss");
            if (pattern.Contains(ValidationAttributeType.DateTimeWithMillisecond)) return RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss.fff");

            if (pattern.Contains(ValidationAttributeType.NumericString) || pattern.Contains(ValidationAttributeType.NonEmptyNumericString)) return RandomGenerator.StringMaker.GetNumeric(100);

            if (pattern.Contains(ValidationAttributeType.WhiteList))
            {
                pattern = ReplaceStringList(pattern, new List<string> { ValidationAttributeType.WhiteList, "(", ")" }, "");
                return pattern?.Split(",")?.FirstOrDefault();
            }

            if (pattern.Contains(ValidationAttributeType.Length))
            {
                var minLength = int.TryParse(pattern.Substring(pattern.IndexOf("(") + 1, pattern.IndexOf(":") - pattern.IndexOf("(") - 1), out int min) ? min : 0;
                var maxLength = int.TryParse(pattern.Substring(pattern.IndexOf(":") + 1, pattern.IndexOf(")") - pattern.IndexOf(":") - 1), out int max) ? max : 0;
                if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
                {
                    if (maxLength > value.ToString().Length - 1)
                        maxLength = value.ToString().Length - 1;
                }

                Random random = new Random();
                var length = random.Next(minLength, maxLength == 0 ? 1000 : maxLength);
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return RandomGenerator.StringMaker.Get(minLength, maxLength == 0 ? 1000 : maxLength);
                }

                return value.ToString().Substring(0, length);
            }

            if (pattern.Contains(ValidationAttributeType.IsIBAN))
            {
                return RandomGenerator.StringMaker.GetIban();
            }

            if (pattern.Contains(ValidationAttributeType.Range) && (typeof(int) == type || typeof(int?) == type))
            {
                var minValue = int.TryParse(pattern.Substring(pattern.IndexOf("(") + 1, pattern.IndexOf("::") - pattern.IndexOf("(") - 1), out int min) ? min : 0;
                var maxValue = int.TryParse(pattern.Substring(pattern.IndexOf("::") + 2, pattern.IndexOf(")") - pattern.IndexOf("::") - 2), out int max) ? max : 0;

                if (maxValue == 0)
                    maxValue = int.MaxValue;

                if (value == null)
                    return RandomGenerator.IntegerMaker.Get(minValue, maxValue);
                else
                    return (int)value;
            }

            if (pattern.Contains(ValidationAttributeType.Range) && (typeof(long) == type || typeof(long?) == type))
            {
                var minValue = long.TryParse(pattern.Substring(pattern.IndexOf("(") + 1, pattern.IndexOf("::") - pattern.IndexOf("(") - 1), out long min) ? min : 0;
                var maxValue = long.TryParse(pattern.Substring(pattern.IndexOf("::") + 2, pattern.IndexOf(")") - pattern.IndexOf("::") - 2), out long max) ? max : 0;
                if (minValue > int.MaxValue)
                {
                    if (maxValue == 0)
                        maxValue = long.MaxValue;

                    if (value == null)
                        return RandomGenerator.LongMaker.Get(minValue, maxValue);
                    else
                        return (long)value;
                }
                else
                {
                    if (maxValue == 0)
                        maxValue = int.MaxValue;

                    if (value == null)
                        return (long)RandomGenerator.IntegerMaker.Get((int)minValue, (int)maxValue);
                    else
                        return (long)value;
                }
            }

            if (pattern.Contains(ValidationAttributeType.Regex))
            {
                var regex = pattern.Substring(pattern.IndexOf("(") + 1, pattern.IndexOf(")") - pattern.IndexOf("(") - 1);
                Xeger xeger = new Xeger(regex, new Random());

                return xeger.Generate();
            }

            else
                return value;
        }

        private static void SetEsbValue<T>(T model, PropertyInfo property)
        {
            var customAttributes = property.GetCustomAttributes().ToList();
            var validations = new List<string>();
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute != null && customAttribute is JsonConverterAttribute jsonConverterAttribute)
                {
                    var attributes = Convert.ToString(jsonConverterAttribute.ConverterParameters?.FirstOrDefault()).Trim().Split(";");
                    foreach (var item in attributes)
                    {
                        var attributeItems = item.Split("=>");
                        validations.Add(attributeItems[0]);
                    }
                }
            }

            if (!validations.Any())
                return;

            string directory = Assembly.GetExecutingAssembly().Location;
            string filePath = Path.Combine(directory, @"..\..\..\..\..\Digital.Test.Unit.Shared\Files\ValidationPriority.txt");
            var validationPriorities = File.ReadAllText(filePath).Split(",").ToList();
            var sortedValidations = new List<string>();

            foreach (var item in validationPriorities)
            {
                foreach (var validation in validations)
                {
                    var validationName = validation;
                    if (validation.Contains("("))
                    {
                        validationName = validation.Remove(validation.IndexOf("("));
                    }

                    if (validationName == item)
                    {
                        sortedValidations.Add(validation);
                        break;
                    }
                }
            }

            object value = property.GetValue(model);
            foreach (var item in sortedValidations)
            {
                value = GenerateByEsbType(value, item, property.PropertyType);
            }

            property.SetValue(model, value);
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

        private static T FindAllInputProperties<T>(T model, bool isList = false, bool isNested = false, string propertyName = null)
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
                    FindPropertiesHasValidation(propertyInfo, isNested);

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetFullPath(listObject[0], true, true, propertyInfo.Name);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                    else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type itemType = propertyType.GetGenericArguments()[0];
                        if (itemType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetFullPath(listObject[0], true, true, propertyInfo.Name);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    FindPropertiesHasValidation(propertyInfo, isNested);

                    var recursiveObject = SetFullPath(propertyValue, false, true, propertyInfo.Name);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                    FindPropertiesHasValidation(propertyInfo, isNested);
            }

            PropertyPath = SetCurrentPath(PropertyPath);

            return model;
        }

        private static void FindPropertiesHasValidation(PropertyInfo propertyInfo, bool isNested)
        {
            var propertyFullName = string.Empty;
            if (isNested)
                propertyFullName = PropertyPath;

            var customAttributes = propertyInfo.GetCustomAttributes().ToList();
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute != null && customAttribute is JsonPropertyAttribute jsonPropertyAttribute)
                {
                    if (jsonPropertyAttribute.Required == Required.Always)
                        ValidationProperties.Add(new PropertyESBValidation { PropertyName = propertyFullName + propertyInfo.Name, PropertyValue = null, ValidationRsCode = RsCodeResource.WrongInputParameters.ToSafeInt() });
                }
                if (customAttribute != null && customAttribute is JsonConverterAttribute jsonConverterAttribute)
                {
                    var attributes = Convert.ToString(jsonConverterAttribute.ConverterParameters?.FirstOrDefault()).Trim().Split(";");
                    foreach (var item in attributes)
                    {
                        var attributeItems = item.Split("=>");
                        if (!string.IsNullOrWhiteSpace(attributeItems.FirstOrDefault()) && attributeItems.FirstOrDefault() == "NonEmptyString")
                        {
                            ValidationProperties.Add(new PropertyESBValidation { PropertyName = propertyFullName + propertyInfo.Name, PropertyValue = string.Empty, ValidationRsCode = RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() });
                            ValidationProperties.Add(new PropertyESBValidation { PropertyName = propertyFullName + propertyInfo.Name, PropertyValue = " ", ValidationRsCode = RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() });
                        }
                    }
                }
            }
        }

        private static bool IsSetInputExceptionValues<T>(T model, PropertyInfo property, string propertyFullName, string currentPath, object exceptionData)
        {
            if (currentPath == propertyFullName)
            {
                property.SetValue(model, exceptionData);
                HasNullValueProperty = true;
                return true;
            }

            return false;
        }

        private static List<InputTest> GetInputObjectsHasExceptionProperty<T>(T model)
        {
            var objectJson = JsonConvert.SerializeObject(model);
            FindAllInputProperties(model);
            List<InputTest> objects = new List<InputTest>();
            foreach (var item in ValidationProperties)
            {
                PropertyCurrentPath = string.Empty;
                HasExceptionValueProperty = false;
                var resultObject = GetObjectWithExceptionValueProperty(model, item);

                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    ContractResolver = new IgnoreJsonAttributesResolver(),
                    Formatting = Formatting.Indented
                };
                string jsonWithoutRequiredCheck = JsonConvert.SerializeObject(resultObject, settings);
                objects.Add(new InputTest { RsCode = new int[1] { item.ValidationRsCode }, RequestBody = jsonWithoutRequiredCheck });
                model = JsonConvert.DeserializeObject<T>(objectJson);
            }

            return objects;
        }

        private static T GetObjectWithExceptionValueProperty<T>(T model, PropertyESBValidation propertyESBValidation, bool isNested = false)
        {
            if (HasExceptionValueProperty)
                return model;

            if (model == null || propertyESBValidation == null || string.IsNullOrWhiteSpace(propertyESBValidation.PropertyName)) return model;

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
                    if (IsSetInputExceptionValues(model, propertyInfo, propertyESBValidation.PropertyName, currentPath, propertyESBValidation.PropertyValue))
                        return model;

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + "[0].";

                            var listObject = propertyValue as IList;
                            GetObjectWithExceptionValueProperty(listObject[0], propertyESBValidation, true);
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
                            GetObjectWithExceptionValueProperty(listObject[0], propertyESBValidation, true);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    if (IsSetInputExceptionValues(model, propertyInfo, propertyESBValidation.PropertyName, currentPath, propertyESBValidation.PropertyValue))
                        return model;

                    PropertyCurrentPath = PropertyCurrentPath + propertyInfo.Name + ".";

                    var recursiveObject = GetObjectWithExceptionValueProperty(propertyValue, propertyESBValidation, true);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                {
                    if (IsSetInputExceptionValues(model, propertyInfo, propertyESBValidation.PropertyName, currentPath, propertyESBValidation.PropertyValue))
                        return model;
                }

                if (HasExceptionValueProperty)
                {
                    PropertyCurrentPath = SetCurrentPath(PropertyCurrentPath);
                    return model;
                }
            }

            PropertyCurrentPath = SetCurrentPath(PropertyCurrentPath);

            return model;
        }

        #endregion

    }

    public class IgnoreJsonAttributesResolver : DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            IList<JsonProperty> props = base.CreateProperties(type, memberSerialization);
            foreach (var prop in props)
            {
                prop.Required = Required.AllowNull;
            }
            return props;
        }
    }
}