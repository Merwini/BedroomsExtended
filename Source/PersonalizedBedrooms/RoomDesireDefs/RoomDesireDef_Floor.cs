using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireDef_Floor : RoomDesireDef
{
    public List<TerrainDef> satisfyingTerrainDefs;

    public List<TerrainTemplateDef> satisfyingTerrainTemplateDefs;

    public HashSet<TerrainDef> terrainDefSet = new();

    public override void ResolveReferences()
    {
        if (!satisfyingTerrainDefs.NullOrEmpty())
        {
            foreach (var item in satisfyingTerrainDefs)
            {
                terrainDefSet.Add(item);
            }
        }
        if (!satisfyingTerrainTemplateDefs.NullOrEmpty())
        {
            foreach (var item in satisfyingTerrainTemplateDefs)
            {
                List<TerrainDef> terrainsFromTemplate = DefDatabase<TerrainDef>.AllDefsListForReading.Where(t => t.defName.StartsWith(item.defName)).ToList();
                if (!terrainsFromTemplate.NullOrEmpty())
                {
                    terrainDefSet.AddRange(terrainsFromTemplate);
                }
                else
                {
                    Log.Error($"[PersonalizedBedrooms] Did not find any TerrainDefs derived from TerrainTemplateDef with defName {item.defName}");
                }
            }
        }
    }
}