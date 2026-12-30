using StardewValley.TerrainFeatures;

namespace TeaLeafMastery;

/// <summary>Mod API for Custom Bush.</summary>
public interface ICustomBushApi
{
    /// <summary>Determines if the given Bush instance is a custom bush.</summary>
    /// <param name="bush">The bush instance to check.</param>
    /// <returns><c>true</c> if the bush is a custom bush.</returns>
    public bool IsCustomBush(Bush bush);
}