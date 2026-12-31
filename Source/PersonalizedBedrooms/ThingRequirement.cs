using System.Collections.Generic;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class ThingRequirement
{
    public string tag;

    public List<ThingDef> satisfyingThings = new();

    public HashSet<ThingDef> allSatisfyingThings = new();

    public int quantityNeeded = 1;

    public QualityCategory minimumQuality = QualityCategory.Awful;
}
