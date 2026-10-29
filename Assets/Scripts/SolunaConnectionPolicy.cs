namespace Soluna
{
    // Persisted by the service so restarting the app cannot reset the five-level allowance.
    public sealed class SolunaConnectionPolicy
    {
        public const int OfflineAllowance=5;
        public int OfflineCompletions {get;private set;}
        public bool RequiresConnection=>OfflineCompletions>=OfflineAllowance;
        public SolunaConnectionPolicy(int saved=0){OfflineCompletions=System.Math.Max(0,saved);}
        public void Completed(bool connected){OfflineCompletions=connected?0:System.Math.Min(OfflineAllowance,OfflineCompletions+1);}
        public void Retried(bool connected){if(connected)OfflineCompletions=0;}
    }
}
