namespace DoomSlinger;

public class Bid 
{
    public Company CompanyBidding { get; set; }
    public BlockData BlockData { get; set; }
    public (float Min, float Max) LifetimeRange { get; } = (20f, 50f);
    public DeltaTimer ExpiryTimer { get; }

    public Bid(Company newCompany, ContentType[] contentTypePool)
    {
        CompanyBidding = newCompany;
        BlockData = new(newCompany, contentTypePool);
        ExpiryTimer = new DeltaTimer(LifetimeRange.Min, LifetimeRange.Max) { AutoRestart = false };
    }

    public bool TickExpiry(double delta) => ExpiryTimer.Delta(delta);
    public bool IsExpiring => ExpiryTimer.Progress >= 0.7f;
    public void PauseExpiry() => ExpiryTimer.Stop();
    public void ResumeExpiry() => ExpiryTimer.Start();
}
