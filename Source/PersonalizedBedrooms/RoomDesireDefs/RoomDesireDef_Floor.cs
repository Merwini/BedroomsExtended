using System.Collections.Generic;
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
                var terrainsFromTemplate = DefDatabase<TerrainDef>.AllDefs.Where(t => t.defName.StartsWith(item.defName));
                if (!terrainsFromTemplate.NullOrEmpty())
                {
                    terrainDefSet.AddRange(terrainsFromTemplate);
                }
                else
                {
                    Log.Error($"[PersonalizedBedrooms] Did not find any TerrainDefs derived from TerrainTemplateDef with defName {TerrainTemplateDef.defName}");
                }
            }
        }
    }
}