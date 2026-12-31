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

        public abstract bool CompatibleWith(RoomDesireDef def, RoomDesireDef other);
    }
