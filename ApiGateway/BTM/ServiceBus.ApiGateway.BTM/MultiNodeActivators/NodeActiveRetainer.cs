using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using System;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using BTM.Domain.HearBeats;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public class NodeActiveRetainer : IDisposable
    {
        #region properties & constructors
        //private bool _recentlyHasBeat = false;
        private System.Threading.Timer _timer;
        private readonly ICurrentNodeStateHolder _currentNodeStateHolder;
        private readonly Options _options;
        private readonly ILogger<NodeActiveRetainer> _logger;
        private readonly NodeControlManager nodeControlManager;

        public NodeActiveRetainer(ICurrentNodeStateHolder currentNodeStateHolder, Options options, ILogger<NodeActiveRetainer> logger, NodeControlManager nodeControlManager)
        {
            _currentNodeStateHolder = currentNodeStateHolder;
            _options = options;
            _logger = logger;
            this.nodeControlManager = nodeControlManager;
        }
        #endregion

        public void Start()
        {
            _timer = new System.Threading.Timer(
                UpdateHeartBeatAsync,
                null,
                new TimeSpan(0),
                TimeSpan.FromMilliseconds(_options.Job.MultiNode.NodeHeartBeatInterval));
        }

        private async void UpdateHeartBeatAsync(object state)
        {
            nodeControlManager.AddOption("HeartBeatNodeActive", _currentNodeStateHolder.IsNodeActive().ToString());

            if (!_currentNodeStateHolder.IsNodeActive())
                return;

            //todo: refactor => get an instance of dbcontext
            using (var dataContext = new TransactionsContext())
            {
                var heartBeat = await dataContext.HeartBeats.FirstOrDefaultAsync();

                if (heartBeat == null || IsAnotherNodeSetAsActiveNode(heartBeat))
                {
                    DeactiveCurrentNode();
                    return;
                }

                try
                {
                    heartBeat.LastHearBeat = DateTime.Now;
                    await dataContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    heartBeat = await dataContext.HeartBeats.FirstOrDefaultAsync();
                    if (IsAnotherNodeSetAsActiveNode(heartBeat))
                        DeactiveCurrentNode();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error in update heart beat on this node - {ex.Message}");
                }
            }
        }

        private bool IsAnotherNodeSetAsActiveNode(HeartBeat heartBeat)
        {
            return heartBeat.NodeId != _currentNodeStateHolder.CurrentNodeId;
        }

        private void DeactiveCurrentNode()
        {
            Stop();
            _currentNodeStateHolder.Deactivate();
        }

        private void Stop()
        {
            //_recentlyHasBeat = false;
            _timer?.Dispose();
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}