using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_BeautyAvg : RoomDesireWorker
{
    // Pretty is scoreStages index 3, is a tier 1 desire
    public override bool IsMet(Pawn pawn, Room room)
    {
        float score = room.GetStat(RoomStatDefOf.Beauty);

        return score >= RoomStatDefOf.Beauty.scoreStages[def.tier + 2].minScore;
    }
}
