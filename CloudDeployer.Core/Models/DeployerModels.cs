using System;

namespace CloudDeployer.Core.Models
{
    public class SystemMetric
    {
        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class RemediationRule
    {
        public string MetricName { get; set; } = string.Empty;
        public double Threshold { get; set; }
        public string Comparison { get; set; } = "GreaterThan"; // GreaterThan, LessThan
        public string ActionType { get; set; } = string.Empty; // RestartProcess, CleanupDisk
        public string Target { get; set; } = string.Empty; // Process name or directory path
    }

    public enum ActionStatus
    {
        Triggered,
        Success,
        Failed
    }

    public class RemediationHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string RuleName { get; set; } = string.Empty;
        public string ActionTaken { get; set; } = string.Empty;
        public ActionStatus Status { get; set; }
        public string Details { get; set; } = string.Empty;
    }
}
