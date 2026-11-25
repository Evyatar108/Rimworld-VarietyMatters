using VarietyMatters;
using Verse;

AssertEqual(
	"Core-Human",
	RaceKeyUtility.GetRaceKey(new ThingDef
	{
		defName = "Human",
		modContentPack = new ModContentPack { Name = "Core" }
	}));

AssertEqual(
	"null-OwnerlessHumanlikeRace",
	RaceKeyUtility.GetRaceKey(new ThingDef { defName = "OwnerlessHumanlikeRace" }));

// The published build keyed a race whose mod has no name as "-<defName>"; a saved setting must keep that key.
AssertEqual(
	"-NamelessOwnerRace",
	RaceKeyUtility.GetRaceKey(new ThingDef
	{
		defName = "NamelessOwnerRace",
		modContentPack = new ModContentPack()
	}));

static void AssertEqual(string expected, string actual)
{
	if (actual != expected)
	{
		throw new InvalidOperationException($"Expected '{expected}', got '{actual}'.");
	}
}
