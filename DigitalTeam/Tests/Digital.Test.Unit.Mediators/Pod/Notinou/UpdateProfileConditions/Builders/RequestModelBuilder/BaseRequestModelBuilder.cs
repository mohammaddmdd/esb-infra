using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; }

        static BaseRequestModelBuilder()
        {
            SuccessRequestModel = BuildValidModel();
            BuildExceptionValues(new List<PropertyDetail>() {
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.From", Value = "06:20:10", DataType = "string" },
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.To", Value = "07:20:10", DataType = "string" },
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.SendTime", Value = "15:45:30", DataType = "string" }
            });
        }

        private static InputRequestTest BuildValidModel()
        {
            var model = BuildSuccessInputRequest(new List<PropertyDetail>() {
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.From", Value = "06:20:10", DataType = "string" },
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.To", Value = "07:20:10", DataType = "string" },
                new PropertyDetail { Name = "Conditions[0].TimeRestriction.SendTime", Value = "15:45:30", DataType = "string" }
            }, true);

            model.Conditions[0].ActionStatement = new List<object>() { new OutputActionStatementTest { Action = "Action", Name = "Name", Type = "Type" } };
            model.Conditions[0].ConditionStatement = new List<object>() { new OutputConditionStatementTest { Field = "Field", Opp = "Opp", Val = "Val" } };

            return model;
        }

        public static TheoryData<InputTest> PropertyExceptionValue
        {
            get
            {
                return PropertyExceptionValueInputModels.SetInputTest();
            }
        }
    }
}