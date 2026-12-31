using System.Collections.Generic;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireWorker_Quality : RoomDesireWorker
{
    RoomDesireDef_Quality Def => def as RoomDesireDef_Quality;

    public override bool IsMet(Pawn pawn, Room room)
    {
        CompPersonalizedBedroom comp = pawn.TryGetComp<CompPersonalizedBedroom>();
        List<Thing> thingsInRoom = comp.thingsInRoomCache;
        QualityCategory minimumQuality = Def.minimumQuality;
        for (int i = 0; i < thingsInRoom.Count; i++)
        {
            Thing thing = thingsInRoom[i];
            if (thing is Building && thing.TryGetComp<CompQuality>() is CompQuality compQuality && compQuality.Quality < minimumQuality)
            {
                return false;
            }
        }
        return true;
    }
}
