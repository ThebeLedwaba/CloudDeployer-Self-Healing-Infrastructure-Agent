using CloudDeployer.Agent;
using CloudDeployer.Agent.Actions;
using CloudDeployer.Core.Interfaces;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/deployer_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSerilog();

// Register Self-Healing Actions
builder.Services.AddSingleton<IRemediationAction, DiskCleanupAction>();

// Register the Main Agent Service
builder.Services.AddHostedService<DeployerWorker>();

var host = builder.Build();
host.Run();
