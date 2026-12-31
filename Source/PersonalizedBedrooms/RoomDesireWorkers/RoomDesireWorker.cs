using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace nuff.PersonalizedBedrooms;

public abstract class RoomDesireWorker
{
    public RoomDesireDef def;

    public abstract bool IsMet(Pawn pawn, Room room);

    public virtual bool CompatibleWith(RoomDesireDef other)
    {
        return true;
    }

    public virtual void PrePopulate()
    {
        return;
    }

    public virtual void PostPopulate()
    {
        return;
    }
}
