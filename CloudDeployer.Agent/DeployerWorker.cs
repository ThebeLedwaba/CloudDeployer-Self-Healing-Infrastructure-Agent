using CloudDeployer.Core.Interfaces;
using CloudDeployer.Core.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CloudDeployer.Agent
{
    public class DeployerWorker : BackgroundService
    {
        private readonly ILogger<DeployerWorker> _logger;
        private readonly IEnumerable<IRemediationAction> _actions;
        private readonly List<RemediationRule> _rules;
        private readonly Random _random = new Random();

        public DeployerWorker(ILogger<DeployerWorker> logger, IEnumerable<IRemediationAction> actions)
        {
            _logger = logger;
            _actions = actions;
            
            // Hardcoded rules for demonstration
            _rules = new List<RemediationRule>
            {
                new RemediationRule { MetricName = "DiskUsage", Threshold = 90, Comparison = "GreaterThan", ActionType = "CleanupDisk", Target = "./temp_logs" },
                new RemediationRule { MetricName = "CPU", Threshold = 85, Comparison = "GreaterThan", ActionType = "LogAlert", Target = "System" }
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CloudDeployer Agent started. Monitoring system health...");

            // Ensure temp directory exists for demonstration
            Directory.CreateDirectory("./temp_logs");

            while (!stoppingToken.IsCancellationRequested)
            {
                var metrics = CollectMetrics();
                
                foreach (var metric in metrics)
                {
                    _logger.LogDebug("Metric: {Name} = {Value}{Unit}", metric.Name, metric.Value, metric.Unit);
                    
                    var rulesToTrigger = _rules.Where(r => r.MetricName == metric.Name).ToList();
                    foreach (var rule in rulesToTrigger)
                    {
                        if (ShouldTrigger(metric.Value, rule))
                        {
                            await ExecuteRemediation(rule);
                        }
                    }
                }

                await Task.Delay(5000, stoppingToken);
            }
        }

        private List<SystemMetric> CollectMetrics()
        {
            // In a real app, use PerformanceCounter or System.Management
            // Mapped to random values for safe demonstration
            return new List<SystemMetric>
            {
                new SystemMetric { Name = "CPU", Value = _random.Next(10, 95), Unit = "%" },
                new SystemMetric { Name = "RAM", Value = _random.Next(20, 80), Unit = "%" },
                new SystemMetric { Name = "DiskUsage", Value = _random.Next(50, 95), Unit = "%" }
            };
        }

        private bool ShouldTrigger(double value, RemediationRule rule)
        {
            return rule.Comparison == "GreaterThan" ? value > rule.Threshold : value < rule.Threshold;
        }

        private async Task ExecuteRemediation(RemediationRule rule)
        {
            _logger.LogWarning("[Alert] Rule triggered: {MetricName} reached threshold. Target: {Target}", rule.MetricName, rule.Target);
            
            var action = _actions.FirstOrDefault(a => a.ActionType == rule.ActionType);
            if (action != null)
            {
                await action.ExecuteAsync(rule.Target);
            }
            else
            {
                _logger.LogInformation("[Alert] Threshold breached, but no automated action assigned for {ActionType}", rule.ActionType);
            }
        }
    }
}
