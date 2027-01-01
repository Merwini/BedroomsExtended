using Verse;

namespace nuff.PersonalizedBedrooms;

[StaticConstructorOnStartup]
public class AddCompToHumanlikes
{
    static AddCompToHumanlikes()
    {
        foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (def.race?.Humanlike != true)
                continue;

            if (def.HasComp<CompPersonalizedBedroom>())
                continue;

            def.comps.Add(new CompProperties_PersonalizedBedroom());
        }
    }
}
