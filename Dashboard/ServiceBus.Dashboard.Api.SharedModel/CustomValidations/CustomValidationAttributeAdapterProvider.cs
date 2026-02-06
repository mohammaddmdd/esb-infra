using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class CustomValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly IValidationAttributeAdapterProvider _baseProvider = new ValidationAttributeAdapterProvider();

        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer stringLocalizer)
        {
            if (attribute is EnumDataTypeAttribute
                || attribute is RSAKeyAttribute
                || attribute is ValidGuidAttribute
                || attribute is RequireSoapTargetNamespace
                || attribute is RequireHeaderOutgoingName
                || attribute is MinValueAttribute
                || attribute is MobileNumberAttribute)
                return new AttributeAdapter(attribute, stringLocalizer);
            else
                return _baseProvider.GetAttributeAdapter(attribute, stringLocalizer);

        }
    }
}
