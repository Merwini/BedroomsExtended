using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace nuff.PersonalizedBedrooms;

[StaticConstructorOnStartup]
class RoomDesireMain
{
    internal static Dictionary<int, List<RoomDesireDef>> desireTierDictionary = new();
    internal static List<RoomDesireDef> desiresSortedByTier = new(); // starting at 0
    internal static int highestTier = 1;

    static RoomDesireMain()
    {
        PopulateTierDictionary();
        PopulateSortedDesireList();
        PopulateDesireUpgrades();
    }

    static void PopulateTierDictionary()
    {
        foreach (var rdd in DefDatabase<RoomDesireDef>.AllDefs)
        {
            int tier = rdd.tier;
            if (!desireTierDictionary.TryGetValue(tier, out var list))
            {
                list = new();
                desireTierDictionary[tier] = list;
            }
            list.Add(rdd);

            if (tier > highestTier)
            {
                highestTier = tier;
            }
        }
    }

    static void PopulateSortedDesireList()
    {
        for (int i = 0; i <= highestTier; i++)
        {
            desireTierDictionary.TryGetValue(i, out var list);
            if (!list.NullOrEmpty())
            {
                desiresSortedByTier.AddRange(list);
            }
        }
    }

    static void PopulateDesireUpgrades()
    {
        for (int i = desiresSortedByTier.Count - 1; i >= 0; i--)
        {
            var rdd = desiresSortedByTier[i];
            var other = rdd.upgradesFrom;
            while (other != null && other != rdd && rdd.allUpgradesFrom.Add(other))
            {
                other.allUpgradesTo.Add(rdd);
                other = other.upgradesFrom;
            }
        }
    }
}
