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
}