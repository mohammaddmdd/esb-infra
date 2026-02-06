using System.Collections.Generic;

namespace Test.Unit.Shared.Models
{
    public class GeneralInputRequestModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public static T BaseModel => GetInitializedObject();

        public static T BuildSuccessInputRequest(List<PropertyDetail> propertyDetails = null, bool hasEsbType = false)
        {
            return BuildCustomizeInputObject(propertyDetails, hasEsbType);
        }
    }
}
