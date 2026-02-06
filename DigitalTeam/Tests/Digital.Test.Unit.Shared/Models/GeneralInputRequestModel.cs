using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Models
{
    public class GeneralInputRequestModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public static List<InputTest> PropertyExceptionValueInputModels { get; set; }

        public static T BaseModel => GetInitializedObject();

        public static void BuildExceptionValues(List<PropertyDetail> propertyDetails = null)
        {
            PropertyExceptionValueInputModels = BuildObjectsWithExceptionValues(propertyDetails);
        }

        public static T BuildSuccessInputRequest(List<PropertyDetail> propertyDetails = null, bool hasEsbType = false)
        {
            return BuildCustomizeInputObject(propertyDetails, hasEsbType);
        }

        public static List<InputTest> BuildObjectsWithExceptionValues(List<PropertyDetail> propertyDetails = null)
        {
            return BuildInputObjectsWithExceptionValues(propertyDetails);
        }
    }
}