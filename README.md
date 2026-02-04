# CloudDeployer: Self-Healing Infrastructure Agent

CloudDeployer is an intelligent monitoring and remediation agent. It continuously tracks critical system metrics and automatically executes "self-healing" actions when unhealthy states are detected, mimicking the behavior of production-grade Site Reliability Engineering (SRE) tools.

## 🚀 Key Features

- **Proactive Monitoring**: Real-time tracking of CPU, RAM, and Disk Usage.
- **Rule-based Remediation**: An extensible rule engine that triggers automated actions based on configurable thresholds.
- **Self-Healing Actions**: Out-of-the-box support for Disk Cleanup and Process Management.
- **Audit Trails**: Detailed logging of all monitored metrics and automated remediation actions via **Serilog**.
- **Managed Background Service**: Built on .NET's `BackgroundService` for resilient, continuous operation.

## 🏗️ Architecture

```mermaid
graph TD
    Monitor[System Metric Monitor] --> RuleEngine[Remediation Rule Engine]
    RuleEngine --> ThresholdCheck{Threshold Breached?}
    ThresholdCheck -->|Yes| Action[Trigger Self-Healing Action]
    ThresholdCheck -->|No| Log[Log Metric & Continue]
    Action --> Notify[Log Action Outcome]
```

## 🛠️ Automated Remediation

- **CleanupDisk**: Automatically purges temporary files or log directories when disk space is low.
- **LogAlert**: Generates high-priority warnings for critical metrics like near-max CPU usage.

## 🏁 Getting Started

1. **Build the Solution**:
   ```bash
   dotnet build
   ```

2. **Run the Agent**:
   ```bash
   cd CloudDeployer.Agent
   dotnet run
   ```

3. **Observe Self-Healing**:
   The agent will begin monitoring. You can check the `logs/deployer_log.txt` to see real-time status and how the agent reacts to simulated metric spikes.

---
Built to demonstrate robust, infrastructure-aware automation logic in C#.
