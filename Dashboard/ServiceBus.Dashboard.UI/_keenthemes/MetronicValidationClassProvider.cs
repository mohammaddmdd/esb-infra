using Microsoft.AspNetCore.Components.Forms;

namespace ServiceBus.Dashboard.UI._keenthemes
{
    public class MetronicValidationClassProvider : FieldCssClassProvider
    {
        public override string GetFieldCssClass(EditContext editContext, in FieldIdentifier fieldIdentifier)
        {
            if (editContext == null)
            {
                throw new ArgumentNullException(nameof(editContext));
            }

            if (!editContext.IsModified() && !editContext.GetValidationMessages().Any())
            {
                return string.Empty;
            }

            bool isValid = !editContext.GetValidationMessages(fieldIdentifier).Any();

            return isValid ? "is-valid1" : "is-invalid";
        }
    }
}
