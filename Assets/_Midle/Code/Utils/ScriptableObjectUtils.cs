using UnityEngine;

public static class ScriptableObjectUtils
{
    private const string RegionsPath = "Data/Regions";

    private static RegionData[] _allRegions;
    public static RegionData[] AllRegions
    {
        get
        {
            if (_allRegions == null || _allRegions.Length == 0)
            {
                _allRegions = Resources.LoadAll<RegionData>(RegionsPath);
            }
            return _allRegions;
        }
    }

    public static RegionData GetFirstRegion()
    {
        RegionData[] regions = AllRegions;
        if (regions == null || regions.Length == 0)
        {
            return null;
        }

        // Find region with no predecessor (starting region)
        foreach (RegionData region in regions)
        {
            bool hasPredecessor = false;
            foreach (RegionData other in regions)
            {
                if (other.nextRegion == region)
                {
                    hasPredecessor = true;
                    break;
                }
            }
            if (!hasPredecessor)
            {
                return region;
            }
        }

        // Fallback to first in array
        return regions[0];
    }

    public static void ClearCache()
    {
        _allRegions = null;
    }
}
