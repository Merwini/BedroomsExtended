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
    private RoomDesireWorker workerInt;
    public RoomDesireWorker Worker
    {
        get
        {
            if (workerInt == null)
            {
                workerInt = (RoomDesireWorker)Activator.CreateInstance(workerClass);
                workerInt.def = this;
            }

            return workerInt;
        }
    }
    
    public int tier = -1;

    public RoomDesireDef upgradesFrom;
    public HashSet<RoomDesireDef> allUpgradesFrom = new(); // not defined in xml
    public HashSet<RoomDesireDef> allUpgradesTo = new(); // not defined in xml

    public List<ThingRequirement> thingRequirements;

    public QualityCategory minimumQuality = QualityCategory.Awful;

    public int minimumQuantity;

    public List<TraitDef> associatedTraits;

    public List<GeneDef> associatedGenes;

    public List<RoyalTitleDef> associatedTitles;

    public override IEnumerable<string> ConfigErrors()
    {
        foreach (var error in base.ConfigErrors())
            yield return error;

        if (workerClass == null)
            yield return "Missing workerClass."; 
        else if (!workerClass.IsSubclassOf(typeof(RoomDesireWorker)))
            yield return "Invalid workerClass.";

        if (upgradesFrom.GetType() != this.GetType())
            yield return "Upgrades from RoomDesireDef of a different type.";

        if (upgradesFrom != null && upgradesFrom.tier >= tier)
            yield return "Upgrades from RoomDesireDef of same or higher tier";
    }
}
