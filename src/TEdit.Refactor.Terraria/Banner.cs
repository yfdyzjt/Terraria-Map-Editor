using System.Collections;

namespace TEdit.Refactor.Terraria;

public sealed class Banner(BannerType type)
{
    public BannerType Type { get; } = type;
    public int KilledMobs { get; set; }
    public ushort ClaimableBanners { get; set; }
}

public sealed class BannerCollection : IReadOnlyCollection<Banner>
{
    private readonly Banner[] _banners;

    internal BannerCollection(int count = 0)
    {
        _banners = new Banner[count];

        for (int i = 0; i < count; i++)
            _banners[i] = new Banner((BannerType)i);
    }

    public int Count => _banners.Length;

    public Banner this[BannerType type] => _banners[(int)type];

    public IEnumerator<Banner> GetEnumerator()
        => ((IEnumerable<Banner>)_banners).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
