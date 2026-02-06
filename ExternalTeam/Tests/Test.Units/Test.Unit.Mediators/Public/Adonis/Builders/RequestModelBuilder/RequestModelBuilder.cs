using Mediator.Ex.Adonis.InsertUpdateTerminal.Models;

namespace Test.Unit.Mediators.Public.Adonis.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public static OutputRequest CreateSuccess(InputRequest input)
        {
            return new OutputRequest()
            {
                SerialNumber=input.SerialNumber,
                TerminalGroup =input.TerminalGroup,
                TerminalModel =input.TerminalModel,
                AtmAddress = input.AtmAddress,
                IsActive = input.IsActive,
                OfficeHours = input.OfficeHours,
                BranchFirstATM = input.BranchFirstATM,
                Region = input.Region,
                Longitude = input.Longitude,
                Latitude = input.Latitude,
                InstallationDate=input.InstallationDate,
                RelocationDateTime =input.RelocationDateTime
            };
        }
    }
}
