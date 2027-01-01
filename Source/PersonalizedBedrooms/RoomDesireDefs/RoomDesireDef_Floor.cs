using System.Collections.Generic;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireDef_Floor : RoomDesireDef
{
    public List<TerrainDef> satisfyingTerrainDefs;

    public List<string> satisfyingTerrainTemplateDefs;

    public HashSet<TerrainDef> terrainDefSet = new();

    public bool acceptAnyFloor;
}