using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_BeautyMax : RoomDesireWorker
{
    public override bool IsMet(Pawn pawn, Room room)
    {
        bool isMet = false;
        CompPersonalizedBedroom comp = pawn.TryGetComp<CompPersonalizedBedroom>();
        foreach (Thing thing in comp.thingsInRoomCache)
        {
            if (thing is Building building && building.GetStatValue(StatDefOf.Beauty) >= def.minimumValue)
            {
                isMet = true;
                break;
            }
        }

        return isMet;
    }
}
