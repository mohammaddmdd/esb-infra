using Microsoft.CSharp;
using ServiceBus.ApiGateway.Core.Infra.Utility;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System.Xml;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class CSharpHelper
    {
        public static (bool hasError, string errors, byte[] dll) ToSafeDllOld(this string sourceCode, DllsForCompileOptions dllForCompile, bool isOutputType)
        {
            byte[] result = null;
            try
            {
                if (string.IsNullOrEmpty(sourceCode))
                    return (true, "InputOutputType is empty", result);
                var provider = new CSharpCodeProvider();
                var parameters = new CompilerParameters
                {
                    GenerateExecutable = false,
                    GenerateInMemory = true,
                    OutputAssembly = $@"Temp\{Guid.NewGuid()}.dll"
                };

                if (!Directory.Exists("Temp"))
                    Directory.CreateDirectory("Temp");

                var currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                var sourceAssemblies = GetAssemblies(sourceCode);
                var appAssemblies = dllForCompile?.AssemblyAndFiles?.Values?.Select(x => x.AssemblyName).Distinct();
                if (sourceAssemblies != null)
                {
                    foreach (var sourceAssembly in sourceAssemblies)
                    {
                        if (appAssemblies != null && appAssemblies.Contains(sourceAssembly))
                        {
                            var assemblyAndFile = dllForCompile.AssemblyAndFiles.Values.FirstOrDefault(x => x.AssemblyName == sourceAssembly);
                            if (assemblyAndFile != null && !string.IsNullOrEmpty(assemblyAndFile.FileName))
                            {
                                if (File.Exists(assemblyAndFile.FileName))
                                    parameters.ReferencedAssemblies.Add(assemblyAndFile.FileName);
                                else
                                if (string.IsNullOrEmpty(Path.GetDirectoryName(assemblyAndFile.FileName)) && File.Exists(Path.Combine(currentPath, assemblyAndFile.FileName)))
                                    parameters.ReferencedAssemblies.Add(Path.Combine(currentPath, assemblyAndFile.FileName));
                                else
                                if (string.IsNullOrEmpty(Path.GetDirectoryName(assemblyAndFile.FileName)) && !File.Exists(Path.Combine(currentPath, assemblyAndFile.FileName)))
                                    parameters.ReferencedAssemblies.Add(assemblyAndFile.FileName);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(dllForCompile?.DllsForCompilePath) && File.Exists(Path.Combine(dllForCompile?.DllsForCompilePath, sourceAssembly + ".dll")))
                                parameters.ReferencedAssemblies.Add(Path.Combine(dllForCompile?.DllsForCompilePath, sourceAssembly + ".dll"));
                            else
                                if (File.Exists(Path.Combine(currentPath, sourceAssembly + ".dll")))
                                parameters.ReferencedAssemblies.Add(Path.Combine(currentPath, sourceAssembly + ".dll"));
                        }
                    }
                }
                var results = provider.CompileAssemblyFromSource(parameters, sourceCode);

                if (!results.Errors.HasErrors)
                {
                    result = File.ReadAllBytes(parameters.OutputAssembly);
                    File.Delete(parameters.OutputAssembly);

                    var type = results.CompiledAssembly.GetTypes().Where(t =>
                        !t.IsInterface && t.GetInterfaces()
                            .Any(a => a.Name.Equals(isOutputType ? "IResponseBody" : "IRequestBody", StringComparison.OrdinalIgnoreCase))).ToList();

                    if (type.Count != 1)
                        return (true, $"{(type.Count == 0 ? "NotFound" : "Multiple")} Implement {(isOutputType ? "IResponseBody" : "IRequestBody")}", result);
                }

                return (results.Errors.HasErrors, results.Errors.ToJson(), result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, result);
            }
        }

        public static (bool hasError, string errors, byte[] dll) ToSafeDll(this string sourceCode, DllsForCompileOptions dllForCompile, bool isOutputType)
        {
            byte[] result = null;
            try
            {
                if (string.IsNullOrEmpty(sourceCode))
                    return (true, "InputOutputType is empty", result);

                var currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                var sourceAssemblies = GetAssemblies(sourceCode);
                var appAssemblies = dllForCompile?.AssemblyAndFiles?.Values?.Select(x => x.AssemblyName).Distinct();

                List<string> refPaths = new List<string>();

                if (sourceAssemblies != null)
                {
                    foreach (var sourceAssembly in sourceAssemblies)
                    {
                        if (appAssemblies != null && appAssemblies.Contains(sourceAssembly))
                        {
                            var assemblyAndFile = dllForCompile.AssemblyAndFiles.Values.FirstOrDefault(x => x.AssemblyName == sourceAssembly);
                            if (assemblyAndFile != null && !string.IsNullOrEmpty(assemblyAndFile.FileName))
                            {
                                if (File.Exists(assemblyAndFile.FileName))
                                    refPaths.Add(assemblyAndFile.FileName);
                                else
                                if (string.IsNullOrEmpty(Path.GetDirectoryName(assemblyAndFile.FileName)) && File.Exists(Path.Combine(currentPath, assemblyAndFile.FileName)))
                                    refPaths.Add(Path.Combine(currentPath, assemblyAndFile.FileName));
                                else
                                if (string.IsNullOrEmpty(Path.GetDirectoryName(assemblyAndFile.FileName)) && !File.Exists(Path.Combine(currentPath, assemblyAndFile.FileName)))
                                    refPaths.Add(assemblyAndFile.FileName);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(dllForCompile?.DllsForCompilePath) && File.Exists(Path.Combine(dllForCompile?.DllsForCompilePath, sourceAssembly + ".dll")))
                                refPaths.Add(Path.Combine(dllForCompile?.DllsForCompilePath, sourceAssembly + ".dll"));
                            else
                                if (File.Exists(Path.Combine(currentPath, sourceAssembly + ".dll")))
                                refPaths.Add(Path.Combine(currentPath, sourceAssembly + ".dll"));
                        }
                    }
                }
                refPaths.Add(typeof(System.Object).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Uri).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Console).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Enumerable).Assembly.Location);
                refPaths.Add(typeof(XmlDocument).Assembly.Location);
                var dd = typeof(Enumerable).GetTypeInfo().Assembly.Location;
                var coreDir = Directory.GetParent(dd);
                refPaths.Add(coreDir.FullName + Path.DirectorySeparatorChar + "netstandard.dll");
                refPaths.Add(coreDir.FullName + Path.DirectorySeparatorChar + "System.Runtime.dll");

                MetadataReference[] references = refPaths.Select(r => MetadataReference.CreateFromFile(r)).ToArray();

                // Give the assembly a unique name
                var assemblyName = "Gen" + Guid.NewGuid().ToString().Replace("-", "") + ".dll";

                // Build the syntax tree
                var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

                // Compile the code
                var compilation = CSharpCompilation.Create(
                    assemblyName,
                    options: new CSharpCompilationOptions(outputKind: OutputKind.DynamicallyLinkedLibrary),
                    syntaxTrees: new List<SyntaxTree> { syntaxTree },
                    references: references);

                // Emit the image of this assembly 
                byte[] image = null;
                using (var ms = new MemoryStream())
                {
                    var emitResult = compilation.Emit(ms);
                    if (!emitResult.Success)
                    {
                        var errorsString = string.Join(Environment.NewLine, emitResult.Diagnostics
                            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                           .Select(diagnostic => $"IsInMetadata:{diagnostic.Location.IsInMetadata}--IsInSource:{diagnostic.Location.IsInSource}--{diagnostic.GetMessage(CultureInfo.CurrentUICulture)}//"));
                        return (true, errorsString, result);
                    }

                    image = ms.ToArray();
                }

                Assembly assembly = null;

                // NETCORE
                using (var stream = new MemoryStream(image))
                    assembly = System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromStream(stream);

                var type = assembly.GetTypes().Where(t =>
                    !t.IsInterface && t.GetInterfaces()
                        .Any(a => a.Name.Equals(isOutputType ? "IResponseBody" : "IRequestBody", StringComparison.OrdinalIgnoreCase))).ToList();

                if (type.Count != 1)
                    return (true, $"{(type.Count == 0 ? "NotFound" : "Multiple")} Implement {(isOutputType ? "IResponseBody" : "IRequestBody")}", result);

                return (false, string.Empty, image);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, result);
            }
        }


        public static (bool hasError, string errors, byte[] dll) ToSafeDll(this string sourceCode, string exportPath)
        {
            byte[] result = null;
            try
            {
                if (string.IsNullOrEmpty(sourceCode))
                    return (true, "InputOutputType is empty", result);

                var currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                var sourceAssemblies = GetAssemblies(sourceCode);
                //var appAssemblies = dllForCompile?.AssemblyAndFiles?.Select(x => x.AssemblyName).Distinct();

                List<string> refPaths = new List<string>();

                if (sourceAssemblies != null)
                {
                    foreach (var sourceAssembly in sourceAssemblies)
                    {
                        if (!string.IsNullOrEmpty(exportPath) && File.Exists(Path.Combine(exportPath, sourceAssembly + ".dll")))
                            refPaths.Add(Path.Combine(exportPath, sourceAssembly + ".dll"));
                        else if (File.Exists(Path.Combine(currentPath, sourceAssembly + ".dll")))
                            refPaths.Add(Path.Combine(currentPath, sourceAssembly + ".dll"));
                    }
                }
                refPaths.Add(typeof(System.Object).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Uri).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Console).GetTypeInfo().Assembly.Location);
                refPaths.Add(typeof(Enumerable).Assembly.Location);
                refPaths.Add(typeof(XmlDocument).Assembly.Location);
                refPaths.Add(typeof(Task).Assembly.Location);
                refPaths.Add(typeof(Annotation).Assembly.Location);
                var dd = typeof(Enumerable).GetTypeInfo().Assembly.Location;
                var coreDir = Directory.GetParent(dd);
                refPaths.Add(coreDir.FullName + Path.DirectorySeparatorChar + "netstandard.dll");
                refPaths.Add(coreDir.FullName + Path.DirectorySeparatorChar + "System.Runtime.dll");

                MetadataReference[] references = refPaths.Select(r => MetadataReference.CreateFromFile(r)).ToArray();

                // Give the assembly a unique name
                var assemblyName = "Gen" + Guid.NewGuid().ToString().Replace("-", "") + ".dll";

                // Build the syntax tree
                var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

                // Compile the code
                var compilation = CSharpCompilation.Create(
                    assemblyName,
                    options: new CSharpCompilationOptions(outputKind: OutputKind.DynamicallyLinkedLibrary),
                    syntaxTrees: new List<SyntaxTree> { syntaxTree },
                    references: references);

                // Emit the image of this assembly 
                byte[] image = null;
                using (var ms = new MemoryStream())
                {
                    var emitResult = compilation.Emit(ms);
                    if (!emitResult.Success)
                    {
                        var errorsString = string.Join(Environment.NewLine, emitResult.Diagnostics
                            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                           .Select(diagnostic => $"IsInMetadata:{diagnostic.Location.IsInMetadata}--IsInSource:{diagnostic.Location.IsInSource}--{diagnostic.GetMessage(CultureInfo.CurrentUICulture)}//"));
                        return (true, errorsString, result);
                    }

                    image = ms.ToArray();
                }

                Assembly assembly = null;

                // NETCORE
                using (var stream = new MemoryStream(image))
                    assembly = System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromStream(stream);

                //var type = assembly.GetTypes().ToList();

                //if (type.Count != 1)
                //    return (true, $"{(type.Count == 0 ? "NotFound" : "Multiple")} Implement {(isOutputType ? "IResponseBody" : "IRequestBody")}", result);

                return (false, string.Empty, image);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, result);
            }
        }

        private static List<string> GetAssemblies(string sourceCode)
        {
            return sourceCode?.Split(';')?.Where(x => x.Trim().StartsWith("using")).Select(x => x.Trim().Replace("using", "").Trim()).ToList();
        }
    }
}
