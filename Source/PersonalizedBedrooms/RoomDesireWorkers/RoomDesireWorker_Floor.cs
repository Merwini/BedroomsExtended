using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_Floor : RoomDesireWorker
{
    public override bool IsMet(Pawn pawn, Room room)
    {
        if (def is not RoomDesireDef_Floor floorDef)
            return false;

        HashSet<TerrainDef> satisfyingTerrains = floorDef.terrainDefSet;
        int cellsPercentageNeeded = floorDef.minimumQuantity;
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
        return ((float)cellsSatisfying / (float)cellsTotal) >= ((float)cellsPercentageNeeded / 100);
    }

    public override bool CompatibleWith(RoomDesireDef other)
    {
        return other is not RoomDesireDef_Floor
            || def.allUpgradesFrom.Contains(other)
            || def.allUpgradesTo.Contains(other);
    }
}
