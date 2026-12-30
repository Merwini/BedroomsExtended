using RimWorld;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using Verse;

namespace nuff.PersonalizedBedrooms;

public class RoomDesireDef : Def
{
    public Type workerClass;
    
    public int tier;

    public List<RoomDesireDef> upgradesFrom;

    public List<RoomDesireDef> incompatibleWith = new List<RoomDesireDef>();

    public List<ThingRequirement> thingRequirements;

    public QualityCategory minimumQuality = QualityCategory.Awful;

    public int minimumQuantity;

    public List<TraitDef> associatedTraits;

    public List<GeneDef> associatedGenes;

    public List<RoyalTitleDef> associatedTitles;

    public RoomDesire registeredDesire;

    public RoomDesire GetRoomDesire()
    {
        return this.registeredDesire;
    }
}
