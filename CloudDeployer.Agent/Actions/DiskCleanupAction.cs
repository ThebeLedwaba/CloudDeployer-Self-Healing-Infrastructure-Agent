using CloudDeployer.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CloudDeployer.Agent.Actions
{
    public class DiskCleanupAction : IRemediationAction
    {
        private readonly ILogger<DiskCleanupAction> _logger;
        public string ActionType => "CleanupDisk";

        public DiskCleanupAction(ILogger<DiskCleanupAction> logger)
        {
            _logger = logger;
        }

        public Task<bool> ExecuteAsync(string target)
        {
            _logger.LogInformation("[Self-Healing] Starting Disk Cleanup on target: {Target}", target);
            
            try
            {
                if (Directory.Exists(target))
                {
                    var files = Directory.GetFiles(target);
                    foreach (var file in files)
                    {
                        try { File.Delete(file); } catch { /* Ignore locked files */ }
                    }
                    _logger.LogInformation("[Self-Healing] Successfully cleaned directory: {Target}", target);
                    return Task.FromResult(true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Self-Healing] Disk Cleanup failed for {Target}", target);
            }

            return Task.FromResult(false);
        }
    }
}
