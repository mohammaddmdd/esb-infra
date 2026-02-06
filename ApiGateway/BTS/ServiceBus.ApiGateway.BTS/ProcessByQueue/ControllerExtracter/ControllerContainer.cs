using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.BTS.ProcessByQueue
{
    public class ControllerContainer
    {
        #region private methods & constructors
        private readonly List<ControllerInfo> _controllerInfoes = new();
        private readonly ILogger<ControllerContainer> _logger;

        public ControllerContainer(ILogger<ControllerContainer> logger)
        {
            _logger = logger;
            ExtractControllers().ForEach(ExtractControllerInfoes);
        }
        #endregion

        public (MethodInfo MethodInfo, Type ControllerType, Type InputType) Get(string controllerPart, string actionPart)
        {
            var matchedControllers = _controllerInfoes.Where(a => a.ControllerRout == controllerPart).ToList();

            if (!matchedControllers.Any())
                return (null, null, null);

            var controller = matchedControllers.First();
            var actions = controller.ActionInfos.Where(a => a.ActionRout == actionPart);
            if (!actions.Any())
                return (null, null, null);

            var inputParameters = actions.First().Methodinfo.GetParameters();
            if (inputParameters.Length == 0)
                return (null, null, null);

            var inputType = Type.GetType(inputParameters[0].ParameterType.AssemblyQualifiedName);

            return (actions.First().Methodinfo, controller.Type, inputType);
        }

        #region private methods
        private List<Type> ExtractControllers()
        {
            var _derived_types = new List<Type>();
            foreach (var domain_assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var assembly_types = domain_assembly.GetTypes()
                  .Where(type => type.IsSubclassOf(typeof(ControllerBase)) && !type.IsAbstract);

                _derived_types.AddRange(assembly_types);
            }

            if (_derived_types.Count == 0)
                _logger.LogError("There is no controller & action");

            return _derived_types;
        }

        private void ExtractControllerInfoes(Type controllerType)
        {
            var controllerInfo = new ControllerInfo() { Type = controllerType };
            SetControllerInfo(controllerInfo);
            SetMethodInfoes(controllerInfo);
            _controllerInfoes.Add(controllerInfo);
        }

        private void SetControllerInfo(ControllerInfo controllerInfo)
        {
            if (!controllerInfo.Type.CustomAttributes.Any())
            {
                SetControllerRoutWithItsName(controllerInfo);
                return;
            }

            var customAttributes = controllerInfo.Type.CustomAttributes.ToList().Where(a => a.AttributeType == typeof(RouteAttribute)).ToList();
            if (!customAttributes.Any())
            {
                SetControllerRoutWithItsName(controllerInfo);
                return;
            }

            var constructorArguments = customAttributes.First().ConstructorArguments;
            if (!constructorArguments.Any() || constructorArguments.First().Value == null)
            {
                SetControllerRoutWithItsName(controllerInfo);
                return;
            }

            var val = constructorArguments.First().Value;
            var strVal = val as string;
            if (string.IsNullOrWhiteSpace(strVal))
            {
                SetControllerRoutWithItsName(controllerInfo);
                return;
            }

            var routParts = strVal.Split("/");
            controllerInfo.ControllerRout = routParts.Last();
            if (controllerInfo.ControllerRout.Contains('[') && controllerInfo.ControllerRout.Contains(']'))
                SetControllerRoutWithItsName(controllerInfo);
        }

        private void SetControllerRoutWithItsName(ControllerInfo controllerInfo)
        {
            controllerInfo.ControllerRout = controllerInfo.Type.Name.Replace("Controller", "");
        }

        private void SetMethodInfoes(ControllerInfo controllerInfo)
        {
            var methodinfoes = controllerInfo.Type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).ToList();
            foreach (var method in methodinfoes)
            {
                var routes = method.GetCustomAttributes<RouteAttribute>().ToList();
                if (routes.Any())
                    controllerInfo.ActionInfos.Add(new ActionInfo { ActionRout = routes.First().Template, Methodinfo = method });
            }
        }

        #endregion
    }
}