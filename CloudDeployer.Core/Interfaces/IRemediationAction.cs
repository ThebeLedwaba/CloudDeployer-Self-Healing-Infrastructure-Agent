using System.Threading.Tasks;

namespace CloudDeployer.Core.Interfaces
{
    public interface IRemediationAction
    {
        string ActionType { get; }
        Task<bool> ExecuteAsync(string target);
    }
}
