namespace TEdit.Refactor.Terraria;

public sealed class BannerProgress
{
    private int[] _killedMobs;
    private ushort[] _claimableBanners;

    internal BannerProgress(int killedMobsLength = 0, int claimableBannersLength = 0)
    {
        _killedMobs = new int[killedMobsLength];
        _claimableBanners = new ushort[claimableBannersLength];
    }

    public int KilledMobsLength => _killedMobs.Length;
    public int ClaimableBannersLength => _claimableBanners.Length;
}
