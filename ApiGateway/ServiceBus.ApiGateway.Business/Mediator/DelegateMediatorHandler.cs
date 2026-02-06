//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//using System;
//using System.Collections.Concurrent;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Threading.Tasks;

//namespace ServiceBus.ApiGateway.Business.Mediator
//{
//    public class DelegateMediatorHandler : IMediatorHandler
//    {
//        private readonly ILogger _logger;
//        private readonly IMemoryCache _memoryCache;
//        private readonly IRequestManager _requestManager;
//        private DateTime _lastChange = DateTime.Now;
//        private readonly IBackendCacheService _cacheService;

//        public DelegateMediatorHandler(ILogger<DelegateMediatorHandler> logger,
//            IMemoryCache memoryCache,
//            IRequestManager requestManager,
//            DispatcherOptions dispatcherOptions,
//            IBackendCacheService cacheService)
//        {
//            _cacheService = cacheService;
//            _logger = logger;
//            _memoryCache = memoryCache;
//            _requestManager = requestManager;

//            var watcher = new FileSystemWatcher(dispatcherOptions.MediatorFileDirectory)
//            {
//                NotifyFilter = NotifyFilters.LastAccess
//                               | NotifyFilters.LastWrite
//                               | NotifyFilters.FileName
//                               | NotifyFilters.DirectoryName,
//                Filter = "Mediator.*.dll"
//            };

//            // Add event handlers.
//            watcher.Changed += OnFileChanged;
//            watcher.Created += OnFileChanged;
//            watcher.Deleted += OnFileRemoved;
//            watcher.Renamed += OnFileRenamed;

//            // Begin watching.
//            watcher.EnableRaisingEvents = true;
//        }

//        public void CacheMediators(string mediatorFileDirectory)
//        {
//            if (!string.IsNullOrWhiteSpace(mediatorFileDirectory))
//            {
//                mediatorFileDirectory = mediatorFileDirectory.TrimEnd('\\') + '\\';

//                if (!Directory.Exists(mediatorFileDirectory))
//                {
//                    Directory.CreateDirectory(mediatorFileDirectory);
//                    _logger.LogWarning("Mediator directory created.");
//                }
                
//                foreach (var file in Directory.GetFiles(mediatorFileDirectory, "*.dll"))
//                {
//                    var dll = Assembly.Load(File.ReadAllBytes(file));
//                    var type = dll.GetTypes().SingleOrDefault(t =>
//                        !t.IsInterface && t.GetInterfaces().Any(a => a.Name == typeof(IBaseMediator).Name));
//                    if (type != null)
//                        _memoryCache.Set(Path.GetFileNameWithoutExtension(file).ToUpper(), type);
//                    else
//                        File.Delete(file);
//                }
//            }
//            else
//                _logger.LogWarning("Mediator's directory is empty");
//        }

//        public async Task CallInFlowMediator(DispatcherMessage dispatcherMessage)
//        {
//            var mediatorType = dispatcherMessage.GetMediator(_memoryCache);
//            if (mediatorType == null)
//            {
//                return;
//            }
//            var converted = Map<Func<DispatcherMessage, ILogger, IRequestManager, IBackendCacheService, Task>>(mediatorType, "MediateInFlow");
//            await converted(dispatcherMessage, _logger, _requestManager, _cacheService);
//        }

//        public async Task CallOutFlowMediator(DispatcherMessage dispatcherMessage)
//        {
//            var mediatorType = dispatcherMessage.GetMediator(_memoryCache);
//            if (mediatorType == null) return;
//            var converted = Map<Func<DispatcherMessage, ILogger, IRequestManager, IBackendCacheService, Task>>(mediatorType, "MediateOutFlow");
//            await converted(dispatcherMessage, _logger, _requestManager, _cacheService);
//        }



//        public T Map<T>(Type type, string methodName) where T : Delegate
//        {
//            var key = $"{type.FullName}.{methodName}";
//            T converted;
//            if (_memoryCache.TryGetValue<T>(key, out var _cachedValue))
//            {
//                converted = _cachedValue;
//            }
//            else
//            {
//                MethodInfo method = type.GetMethod(methodName,
//                    new Type[]
//                    {
//                        typeof(DispatcherMessage), typeof(ILogger), typeof(IRequestManager),
//                        typeof(IBackendCacheService)
//                    });
//                if (method == null) return default;
//                var _delegate = Delegate.CreateDelegate(typeof(T), null, method);
//                converted = _delegate as T;
//                //if (!Cache.TryAdd(key, _delegate))
//                _memoryCache.Set(key, _delegate);
//            }
//            return converted;
//        }


//        #region Mediators' Folder Watchers

//        private void OnMediatorChanged(string fullPath, WatcherChangeTypes changeTypes)
//        {
//            try
//            {
//                if (DateTime.Now.Subtract(_lastChange).Seconds < 1)
//                    return;
//                _logger.LogInformation($"Try to {changeTypes}. File: {fullPath}.");

//                _lastChange = DateTime.Now;


//                var dll = Assembly.Load(File.ReadAllBytes(fullPath));
//                {
//                    var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name == typeof(IBaseMediator).Name));
//                    if (type != null)
//                    {
//                        _memoryCache.Set(Path.GetFileNameWithoutExtension(fullPath).ToUpper(), Activator.CreateInstance(type));
//                        _logger.LogInformation($"File: {fullPath} changed.");
//                    }
//                    else
//                        File.Delete(fullPath);
//                }

//                DeleteExtraFiles(fullPath);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error on ChangedMediators");
//            }
//        }

//        private void OnFileRemoved(object source, FileSystemEventArgs e)
//        {
//            try
//            {
//                _memoryCache.Remove(Path.GetFileNameWithoutExtension(e.FullPath)?.ToUpper());
//                _logger.LogInformation($"File: {e.FullPath} {e.ChangeType}");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error on removing mediator");
//            }
//        }

//        private void OnFileChanged(object source, FileSystemEventArgs e)
//        {
//            OnMediatorChanged(e.FullPath, e.ChangeType);
//        }

//        private void OnFileRenamed(object source, RenamedEventArgs e)
//        {
//            try
//            {
//                OnMediatorChanged(e.FullPath, e.ChangeType);
//                _memoryCache.Remove(Path.GetFileNameWithoutExtension(e.OldFullPath)?.ToUpper());

//                Console.WriteLine($@"File: {e.OldFullPath} renamed to {e.FullPath}");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error on renaming mediator");
//            }
//        }

//        private void DeleteExtraFiles(string mediatorFileDirectory)
//        {
//            try
//            {
//                foreach (var extraFiles in Directory.GetFiles(mediatorFileDirectory).Where(name => !name.EndsWith(".dll")))
//                    File.Delete(extraFiles);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogWarning(ex, "Cannot remove extra files");
//            }
//        }

//        public Task CallGlobalFunctionMediator(DispatcherMessage dispatcherMessage)
//        {
//            throw new NotImplementedException();
//        }

//        #endregion
//    }
//}
