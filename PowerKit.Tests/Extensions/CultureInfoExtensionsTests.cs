using System.Globalization;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class CultureInfoExtensionsTests
{
    [Test]
    public void GetParents_Test()
    {
        // Act & assert
        new CultureInfo("en-US")
            .GetParents()
            .Should()
            .Equal(new CultureInfo("en"), CultureInfo.InvariantCulture);

        new CultureInfo("en").GetParents().Should().Equal(CultureInfo.InvariantCulture);

        CultureInfo.InvariantCulture.GetParents().Should().BeEmpty();
    }

    [Test]
    public void GetSelfAndParents_Test()
    {
        // Act & assert
        new CultureInfo("en-US")
            .GetSelfAndParents()
            .Should()
            .Equal(new CultureInfo("en-US"), new CultureInfo("en"), CultureInfo.InvariantCulture);

        new CultureInfo("en")
            .GetSelfAndParents()
            .Should()
            .Equal(new CultureInfo("en"), CultureInfo.InvariantCulture);

        CultureInfo
            .InvariantCulture.GetSelfAndParents()
            .Should()
            .Equal(CultureInfo.InvariantCulture);
    }
}
