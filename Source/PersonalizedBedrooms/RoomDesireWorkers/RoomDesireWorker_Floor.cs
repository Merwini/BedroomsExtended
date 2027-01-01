using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_Floor : RoomDesireWorker
{
    RoomDesireDef_Floor Def => def as RoomDesireDef_Floor;

    public override bool IsMet(Pawn pawn, Room room)
    {
        HashSet<TerrainDef> satisfyingTerrains = Def.terrainDefSet;
        float cellsPercentageNeeded = Def.minimumValue / 100f;
        int cellsSatisfying = 0;
        int cellsTotal = 0;
        foreach (IntVec3 cell in room.Cells)
        {
            cellsTotal++;
            var cellTerrain = cell.GetTerrain(room.Map);
            if (satisfyingTerrains.Contains(cellTerrain))
            {
                cellsSatisfying++;
            }
        }
        return ((float)cellsSatisfying / cellsTotal) >= cellsPercentageNeeded;
    }

    public override bool CompatibleWith(RoomDesireDef other)
    {
        return other is not RoomDesireDef_Floor
            || Def.allUpgradesFrom.Contains(other)
            || Def.allUpgradesTo.Contains(other);
    }

    public override void PrePopulate()
    {
        if (Def.acceptAnyFloor)
        {
            foreach (var terrain in DefDatabase<TerrainDef>.AllDefs)
            {
                if (terrain.IsFloor)
                {
                    Def.terrainDefSet.Add(terrain);
                }
            }
            return;
        }

        foreach (var item in Def.satisfyingTerrainDefs ?? [])
        {
            Def.terrainDefSet.Add(item);
        }

        foreach (var item in Def.satisfyingTerrainTemplateDefs ?? [])
        {
            List<TerrainDef> terrainsFromTemplate = DefDatabase<TerrainDef>.AllDefsListForReading.Where(t => t.defName.StartsWith(item)).ToList();
            if (!terrainsFromTemplate.NullOrEmpty())
            {
                Def.terrainDefSet.AddRange(terrainsFromTemplate);
            }
        }
    }

    public override void PostPopulate()
    {
        foreach (RoomDesireDef_Floor item in Def.allUpgradesTo ?? [])
        {
            Def.terrainDefSet.UnionWith(item.terrainDefSet);
        }
    }
}
