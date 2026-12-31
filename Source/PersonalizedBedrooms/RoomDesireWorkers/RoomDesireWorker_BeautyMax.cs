using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using RimWorld;

namespace nuff.PersonalizedBedrooms;

class RoomDesireWorker_BeautyMax : RoomDesireWorker
{
    public override bool IsMet(Pawn pawn, Room room)
    {
        bool isMet = false;
        CompPersonalizedBedroom comp = pawn.TryGetComp<CompPersonalizedBedroom>();
        foreach (Thing thing in comp.thingsInRoomCache)
        {
            if (thing is Building building && building.GetStatValue(StatDefOf.Beauty) >= def.minimumBeauty)
            {
                isMet = true;
                break;
            }
        }

        return isMet;
    }
}
