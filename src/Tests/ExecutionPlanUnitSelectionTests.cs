using BriefingRoom4DCS.Data;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanUnitSelectionTests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanUnitSelectionTests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void TheaterTemplateSpecificUnitsAreReplacedWhenNotValidForCoalition()
    {
        var templateLocation = new DBEntryTheaterTemplateLocation
        {
            Coordinates = new Coordinates(0, 0),
            Locations =
            [
                new DBEntryTemplateUnit
                {
                    DCSID = "BTR-80",
                    UnitTypes = [UnitFamily.VehicleAPC],
                    RelativeCoords = new Coordinates(0, 0),
                    Heading = 0,
                }
            ],
            LocationType = TheaterTemplateLocationType.BASE,
        };
        var familyMap = new Dictionary<UnitFamily, List<string>>
        {
            [UnitFamily.VehicleAPC] = ["M-113"]
        };

        var (units, positionMap) = templateLocation.CreateTemplatePositionMap(familyMap);

        Assert.Equal(["M-113"], units);
        Assert.Equal("M-113", positionMap.Single().DCSID);
    }

    [Fact]
    public void Btr60IsNotAnIsraeliOperator()
    {
        var btr60 = fixture.Db.GetEntry<DBEntryJSONUnit>("BTR-60");

        Assert.NotNull(btr60);
        Assert.DoesNotContain(Country.Israel, btr60.Operators.Keys);
    }
}
