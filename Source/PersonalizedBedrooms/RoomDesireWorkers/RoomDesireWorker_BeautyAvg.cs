using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_BeautyAvg : RoomDesireWorker
{
    public override bool IsMet(Pawn pawn, Room room)
    {
        float score = room.GetStat(RoomDesireDefOf.Beauty);

        return score >= RoomDesireDefOf.Beauty.scoreStages[def.tier + 1].minScore;
    }
}
