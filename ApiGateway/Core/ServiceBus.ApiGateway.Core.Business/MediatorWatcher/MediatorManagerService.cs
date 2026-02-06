using Microsoft.Extensions.Caching.Memory;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.MediatorWatcher
{
    public static class MediatorManagerService
    {
        private static readonly Timer Timer = new Timer(DoWork, null, Timeout.Infinite, 1000);
        private static IMemoryCache _memoryCache;
        private static DateTime _lastMediatorChangeDate = DateTime.MinValue;
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private static readonly SemaphoreSlim GetMediatorSemaphore = new SemaphoreSlim(1, 1);
        private static long RunCount;
        private static IObjectStorageManagement _objectStorage;
        private static ConcurrentStack<string> addedMediatorKeys = new ConcurrentStack<string>();
        private static Regex versionRegex = new Regex("\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}");
        public static string AppVersion;

        public static void SetAppVersion(string appVersion)
        {
            AppVersion = appVersion.ToFixVersion();
            if (AppVersion != null)
            {
                var splitedVersion = AppVersion.Split('.');
                AppVersion = $"{splitedVersion[0]}.{splitedVersion[1]}.{splitedVersion[2]}.0";
            }
        }

        public static async Task Init(IMemoryCache memoryCache, IObjectStorageManagement objectStorage)
        {
            _objectStorage = objectStorage;
            using (LogContext.PushProperty(Constants.RequestId, $"MediatorManagerServiceRun: {RunCount}"))
            {
                try
                {
                    StaticLogger.Logger.Debug("MediatorManagerService running.");

                    _memoryCache = memoryCache;
                    if (!SystemSettings.RequestManagerOptions.LoadMediatorsFromDB)
                        await CacheMediatorsFromDisk(SystemSettings.RequestManagerOptions.MediatorFileDirectory);

                    var now = DateTime.Now;
                    var startTime = SystemSettings.RequestManagerOptions.MediatorWatcherStartTime;
                    if (TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.MediatorWatcherInterval).TotalDays >= 1)
                    {
                        var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                        startTime = now <= today ? today : today.AddDays(1);
                    }
                    else
                    {
                        var dayIntervalMinutes = TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.MediatorWatcherInterval).TotalMinutes;

                        if (now > startTime)
                            do startTime = startTime.AddMinutes(dayIntervalMinutes);
                            while (startTime < now);
                        else
                        {
                            var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                            while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes) startTime = startTime.Subtract(timeSpan);
                        }
                    }

                    var dueTime = (int)(startTime - DateTime.Now).TotalMilliseconds;
                    Timer.Change(dueTime, SystemSettings.RequestManagerOptions.MediatorWatcherInterval);
                }
                catch (Exception ex)
                {
                    StaticLogger.Logger.Error(ex, "MediatorManagerService Error.");
                    throw;
                }
            }
        }

        private static void DoWork(object state)
        {
            RunCount++;
            using (LogContext.PushProperty(Constants.RequestId, $"MediatorManagerServiceRun: {RunCount}"))
            {
                try
                {
                    //StaticLogger.Logger.Debug("Try to execute MediatorManagerService.");

                    if (!_runningFlag)
                    {
                        RunningSemaphore.WaitOne();

                        if (_runningFlag)
                        {
                            RunningSemaphore.Release();
                            StaticLogger.Logger.Debug("Another Job is Running !!!??", "MediatorManagerService Job is in running state.");
                            return;
                        }

                        _runningFlag = true;
                        RunningSemaphore.Release();
                    }
                    else
                    {
                        StaticLogger.Logger.Debug("Another MediatorManagerServiceer Job is Running !!!??", "MediatorManagerService Job is in running state.");
                        return;
                    }
                    StaticLogger.Logger.Debug($"MediatorManagerService is working.");
                    if (SystemSettings.RequestManagerOptions.MediatorWatcherEnabled)
                        DoAction();
                    else
                        StaticLogger.Logger.Debug("MediatorManagerService is disable.");

                    StaticLogger.Logger.Debug("MediatorManagerService is finished.");
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();

                }
                catch (Exception ex)
                {
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                    StaticLogger.Logger.Error(ex, ex.Message);
                }
            }
        }

        private static async void DoAction()
        {
            try
            {
                if (!SystemSettings.RequestManagerOptions.LoadMediatorsFromDB)
                {
                    if (!Directory.Exists(SystemSettings.RequestManagerOptions.MediatorFileDirectory))
                    {
                        StaticLogger.Logger.Error("Mediator directory not found.");
                        return;
                    }

                    var maxCreationTime = DateTime.MinValue;
                    var mediatorFiles = new DirectoryInfo(SystemSettings.RequestManagerOptions.MediatorFileDirectory).GetFiles("Mediator.*.dll", SearchOption.TopDirectoryOnly);

                    foreach (var item in mediatorFiles)
                        if (File.GetLastWriteTime(item.FullName) > maxCreationTime)
                            maxCreationTime = File.GetLastWriteTime(item.FullName);

                    if (_lastMediatorChangeDate == DateTime.MinValue)
                        _lastMediatorChangeDate = maxCreationTime;

                    if (_lastMediatorChangeDate >= maxCreationTime)
                    {
                        return;
                    }

                    var changedMediators = mediatorFiles.Where(a => File.GetLastWriteTime(a.FullName) > _lastMediatorChangeDate);
                    StaticLogger.Logger.Debug($"Changed mediator count: {changedMediators.Count()}.");

                    foreach (var file in changedMediators)
                    {
                        try
                        {
                            string version = FileVersionInfo.GetVersionInfo(file.FullName).FileVersion;
                            string filename = Path.GetFileNameWithoutExtension(file.FullName);
                            var isOk = await AddMediatorFileToCache(await File.ReadAllBytesAsync(file.FullName), filename, version);

                            if (!isOk)
                                File.Delete(file.FullName);
                        }
                        catch (Exception ex)
                        {
                            StaticLogger.Logger.Error(ex, $"Cloud not load Mediator. Mediator: {file.FullName}.");
                        }
                    }

                    _lastMediatorChangeDate = maxCreationTime;
                }
                else
                {
                    await ReloadMediators(addedMediatorKeys.ToList());
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex.Message, ex);
            }
        }

        public static string GetMediatorCacheKey(string mediatorFilename, string version) =>
            $"{mediatorFilename?.Trim().ToFixFilename(".dll")}:{version.ToFixVersion()}".ToUpper();

        public static string GetFixedVersion(string version) => version.ToFixVersion();
        public static string GetFixedFilename(string filename, string extention) => filename.ToFixFilename(extention);

        public static async Task CacheMediatorsFromDisk(string mediatorFileDirectory)
        {
            StaticLogger.Logger.Debug("Try to CacheMediatorsFromDisk.");
            mediatorFileDirectory = Path.Combine(Directory.GetCurrentDirectory(), mediatorFileDirectory).ToString();
            if (!string.IsNullOrWhiteSpace(mediatorFileDirectory))
            {
                mediatorFileDirectory = mediatorFileDirectory.TrimEnd('\\');

                if (!Directory.Exists(mediatorFileDirectory))
                {
                    Directory.CreateDirectory(mediatorFileDirectory);
                    StaticLogger.Logger.Debug("Mediator directory created.");
                }

                var files = Directory.GetFiles(mediatorFileDirectory, "Mediator.*.dll", SearchOption.TopDirectoryOnly);

                //Stopwatch stopwatch = Stopwatch.StartNew();

                var tasks = files.Select((a) => Task.Run(async () =>
                {
                    string version = FileVersionInfo.GetVersionInfo(a).FileVersion;
                    string filename = Path.GetFileNameWithoutExtension(a);
                    var isOk = await AddMediatorFileToCache(await File.ReadAllBytesAsync(a), filename, version);

                    if (!isOk)
                        File.Delete(a);
                }));

                Parallel.ForEach(tasks, new ParallelOptions { MaxDegreeOfParallelism = GetProcessorCount() }, t => { t.Wait(); });
                //await Task.WhenAll(tasks);

                //stopwatch.Stop();
                //var delay = stopwatch.ElapsedMilliseconds;

                DeleteExtraFiles(mediatorFileDirectory);
            }
            else
                StaticLogger.Logger.Warning("Mediator's directory is empty");
        }

        public static async Task GetMediatorFromDB(string mediatorFileName, string version = null)
        {
            StaticLogger.Logger.Debug($"Try to GetMediatorFromDB. name: {mediatorFileName}:{version} path: {SystemSettings.RequestManagerOptions.MediatorFileDirectory}");
            var mediator = await _objectStorage.GetObjectAsync(SystemSettings.RequestManagerOptions.MediatorFileDirectory, mediatorFileName.ToFixFilename(".dll"), version);
            if (mediator == null)
                StaticLogger.Logger.Debug($"mediator not found. name: {mediatorFileName} ver: {version} path: {SystemSettings.RequestManagerOptions.MediatorFileDirectory}");
            else
            {
                await AddMediatorFileToCache(Convert.FromBase64String(mediator.Base64File), mediator.Filename, mediator.VersionFile);
                if (_lastMediatorChangeDate < mediator.CreateAt) _lastMediatorChangeDate = mediator.CreateAt;
            }

        }

        public static async Task<T> GetMediator<T>(string mediatorFileName, string version = null, LogState? logState = 0)
        {
            try
            {
                var mediator = _memoryCache.Get<T>(GetMediatorCacheKey(mediatorFileName, version));
                if (mediator is null && SystemSettings.RequestManagerOptions.LoadMediatorsFromDB)
                {
                    version = version.ToFixVersion();

                    try
                    {
                        await GetMediatorSemaphore.WaitAsync();
                        mediator = _memoryCache.Get<T>(GetMediatorCacheKey(mediatorFileName, version));
                        if (mediator is null)
                        {
                            await GetMediatorFromDB(mediatorFileName, version);
                            mediator = _memoryCache.Get<T>(GetMediatorCacheKey(mediatorFileName, version));
                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    finally
                    {
                        GetMediatorSemaphore.Release();
                    }
                }

                return mediator;
            }
            catch (Exception)
            {
                // ignored
            }

            return default;
        }

        private static async Task ReloadMediators(List<string> mediatorFilenames)
        {
            var mediators = await _objectStorage.GetObjectsAsync(SystemSettings.RequestManagerOptions.MediatorFileDirectory, mediatorFilenames, _lastMediatorChangeDate);

            var tasks = mediators.Select((mediator) => Task.Run(async () =>
            {
                if (mediator.CreateAt > _lastMediatorChangeDate) _lastMediatorChangeDate = mediator.CreateAt;
                await AddMediatorFileToCache(Convert.FromBase64String(mediator.Base64File), mediator.Filename, mediator.VersionFile);
            }));

            Parallel.ForEach(tasks, new ParallelOptions { MaxDegreeOfParallelism = GetProcessorCount() }, t => { t.Wait(); });
        }

        private static Task<bool> AddMediatorFileToCache(byte[] file, string filename, string version)
        {
            try
            {
                var dll = Assembly.Load(file);

                var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name == typeof(IBaseMediator).Name));
                if (type != null)
                {
                    SetObjectToCache(filename, version, type);
                    StaticLogger.Logger.Debug($"File: {filename}:{version} cached.");
                    return Task.FromResult(true);
                }
                else
                {
                    StaticLogger.Logger.Debug($"File: {filename}:{version} not inherit of IBaseMediator.");
                    return Task.FromResult(false);
                }

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"File: {filename} not loaded." + ex.Message);
                return Task.FromResult(false);
            }
        }

        private static void SetObjectToCache(string mediatorName, string version, Type type)
        {
            _memoryCache.Set(GetMediatorCacheKey(mediatorName, version), Activator.CreateInstance(type));
            if (!addedMediatorKeys.Any(m => m == GetMediatorCacheKey(mediatorName, version)))
                addedMediatorKeys.Push(GetMediatorCacheKey(mediatorName, version));
        }

        private static int GetProcessorCount()
        {
            try
            {
                return (Environment.ProcessorCount / 2) + 1;
            }
            catch
            {
                return 3;
            }

        }

        private static void DeleteExtraFiles(string mediatorFileDirectory)
        {
            try
            {
                foreach (var extraFiles in Directory.GetFiles(mediatorFileDirectory).Where(name => !name.EndsWith(".dll")))
                    File.Delete(extraFiles);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "Cannot remove extra files");
            }
        }

        private static string ToFixVersion(this string version)
        {
            if ((string.IsNullOrWhiteSpace(version) || SystemSettings.RequestManagerOptions?.LoadMediatorsFromDB == false)
                && !string.IsNullOrWhiteSpace(AppVersion)) return AppVersion;

            var match = versionRegex?.Match(version);
            if (match.Success)
                return match.Value;
            return version;
        }

        private static string ToFixFilename(this string filename, string extention)
        {
            if (filename.EndsWith(extention)) return filename;
            if (!extention.StartsWith(".")) filename += ".";
            return $"{filename}{extention}";
        }
    }
}
