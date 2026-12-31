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
        
        FrontFillUpgrades();
        FillIncompatibilities();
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

    static void FrontFillUpgrades()
    {
        for (int i = 0; i < desiresByTier.Count; i++)
        {
            foreach (RoomDesire rd in desiresByTier[i])
            {
                List<RoomDesireDef> rddList = rd.def.upgradesFrom;
                if (rddList?.Count > 0)
                {
                    // Create a separate collection to store the items to add to upgradesFrom
                    HashSet<RoomDesire> upgradesToAdd = new HashSet<RoomDesire>();
                    for (int j = 0; j < rddList.Count; j++)
                    {
                        upgradesToAdd.Add(desiresDictionary.TryGetValue(rddList[j]));
                    }

                    // Add the items from upgradesToAdd to the upgradesFrom set
                    foreach (RoomDesire rd2 in upgradesToAdd)
                    {
                        rd.upgradesFrom.Add(rd2);
                    }

                    // After adding the immediate upgrades, add all upgrades from the upgradesFrom sets of those upgrades
                    foreach (RoomDesire rd2 in upgradesToAdd)
                    {
                        rd.upgradesFrom.UnionWith(rd2.upgradesFrom);
                    }
                }
            }
        }
    }

    static void FillIncompatibilities()
    {
        //make sure incompatibilities are reciprocal
        foreach (RoomDesire rd in desiresDictionary.Values)
        {
            foreach (RoomDesire rd2 in rd.incompatibleWith)
            {
                rd2.incompatibleWith.Add(rd);
            }
        }

        //make all floors incompatible with each other, unless they upgrade to or from each other
        foreach (RoomDesire desireA in terrainDesires)
        {
            foreach (RoomDesire desireB in terrainDesires)
            {
                // Skip if either contains the other in upgradesFrom
                if (desireA.upgradesFrom.Contains(desireB) || desireB.upgradesFrom.Contains(desireA))
                    continue;

                // Add each other to incompatibleWith
                desireA.incompatibleWith.Add(desireB);
                desireB.incompatibleWith.Add(desireA);
            }
        }
    }
}
