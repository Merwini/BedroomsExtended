using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireDef_Things : RoomDesireDef
{
    public List<ThingRequirement> thingRequirements = new();

    public Dictionary<ThingDef, ThingRequirement> thingDefsToRequirements = new();

    public override IEnumerable<string> ConfigErrors()
    {
        foreach (var error in base.ConfigErrors())
            yield return error;

        foreach (var tr in thingRequirements)
        {
            if (tr.tag != null && thingRequirements.Any(t => t != tr && tr.tag.EqualsIgnoreCase(t.tag)))
                yield return $"Two or more ThingRequirements have the tag {tr.tag}";
        }

        var sharedThings = thingRequirements
            .SelectMany(tr => tr.satisfyingThings.Distinct())
            .Where(thing => thing != null)
            .GroupBy(thing => thing)
            .Where(group => group.Count() > 1);

        foreach (var group in sharedThings)
            yield return $"ThingDef '{group.Key.defName}' appears in multiple ThingRequirements.";
    }
}
