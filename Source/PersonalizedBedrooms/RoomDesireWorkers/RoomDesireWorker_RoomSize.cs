using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

class RoomDesireWorker_RoomSize : RoomDesireWorker
{
    public override bool IsMet(Pawn pawn, Room room)
    {
        float score = room.GetStat(RoomStatDefOf.Space);

        return score >= RoomStatDefOf.Space.scoreStages[def.tier + 1].minScore;
    }
}
