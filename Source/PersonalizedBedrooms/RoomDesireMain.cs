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
    internal static int highestTier = 1;

    static RoomDesireMain()
    {
        SortDesiresByTier();
        FrontFillUpgrades();
        FillIncompatibilities();
    }

    static void SortDesiresByTier()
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

    static void Sorttier(RoomDesire rd)
    {
        switch (rd.tier)
        {
            case 1:
                desiresByTier[0].Add(rd);
                break;
            case 2:
                desiresByTier[1].Add(rd);
                break;
            case 3:
                desiresByTier[2].Add(rd);
                break;
            case 4:
                desiresByTier[3].Add(rd);
                break;
            case 5:
                desiresByTier[4].Add(rd);
                break;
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
