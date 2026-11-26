namespace VarietyMatters
{
	using Verse;

	internal static class RaceKeyUtility
	{
		public static string GetRaceKey(ThingDef thingDef)
		{
			// A race with no owning mod used to crash the key lookup; it gets the "null" owner.
			// Every other race keeps the key earlier versions saved, even when its mod has no name.
			if (thingDef.modContentPack == null)
			{
				return "null-" + thingDef.defName;
			}

			return thingDef.modContentPack.Name + "-" + thingDef.defName;
		}
	}
}
