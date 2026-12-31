using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;
using RimWorld.BaseGen;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_Things : RoomDesireWorker
{
    RoomDesireDef_Things Def => def as RoomDesireDef_Things;

    public override bool IsMet(Pawn pawn, Room room)
    {
        CompPersonalizedBedroom comp = pawn.TryGetComp<CompPersonalizedBedroom>();
        List<Thing> thingsInRoom = comp.thingsInRoomCache;
        List<ThingRequirement> thingRequirements = Def.thingRequirements;
        var dict = CreateThingRequirementCountdownDictionary(thingRequirements);
        for (int i = 0; i < thingsInRoom.Count; i++)
        {
            Thing thing = thingsInRoom[i];
            if (Def.thingDefsToRequirements.TryGetValue(thing.def, out var thingRequirement)
                && dict.TryGetValue(thingRequirement, out var neededRemaining)
                && (thing.TryGetComp<CompQuality>() is not CompQuality compQuality
                    || compQuality.Quality >= thingRequirement.minimumQuality))
            {
                if (neededRemaining <= 1)
                {
                    dict.Remove(thingRequirement);

                    if (dict.Count == 0)
                        return true;
                }
                else
                {
                    dict[thingRequirement] = neededRemaining - 1;
                }
            }
        }
        return dict.Count == 0;
    }

    public override void PrePopulate()
    {
        List<ThingRequirement> list = Def.thingRequirements;
        for (int i = 0; i < list.Count; i++)
        {
            ThingRequirement tr = list[i];
            tr.allSatisfyingThings.AddRange(tr.satisfyingThings);
        }
    }

    public override void PostPopulate()
    {
        BackfillSatisfyingThings();
        PopulateDictionary();
    }

    // Combines satisfyingThings for upgraded versions of RoomDesireDef, matching via tag on the ThingRequirement
    private void BackfillSatisfyingThings()
    {
        List<ThingRequirement> thingRequirements = Def.thingRequirements;
        foreach (var tr in thingRequirements)
        {
            string tag = tr.tag;
            if (tag == null)
                continue;

            foreach (RoomDesireDef_Things item in Def.allUpgradesTo ?? [])
            {
                ThingRequirement other = item.thingRequirements.FirstOrDefault(x => x.tag != null && x.tag.EqualsIgnoreCase(tag));
                if (other != null)
                {
                    tr.allSatisfyingThings.UnionWith(other.allSatisfyingThings);
                }
            }
        }
    }

    private void PopulateDictionary()
    {
        foreach (var tr in Def.thingRequirements)
        {
            foreach (var td in tr.allSatisfyingThings)
            {
                Def.thingDefsToRequirements[td] = tr;
            }
        }

        // TODO theoretically possible to include the same ThingDef in multiple ThingRequirements
        // if it is added by inheriting it from ones it upgradesTo that have it under a differently tagged ThingRequirement
    }

    private Dictionary<ThingRequirement, int> CreateThingRequirementCountdownDictionary(List<ThingRequirement> list)
    {
        Dictionary<ThingRequirement, int> dict = new();
        foreach (var tr in list)
        {
            dict[tr] = tr.quantityNeeded;
        }

        return dict;
    } 
}
