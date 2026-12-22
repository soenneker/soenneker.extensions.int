using AwesomeAssertions;
using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Extensions.Int.Tests;

public class IntExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {
    }

    [Test]
    public void ToGuidString_ValidInteger_ProducesValidGuidFormat()
    {
        // Arrange
        const int value = 123456789;

        // Act
        string guidString = value.ToGuidString();

        // Assert
        guidString.Should().MatchRegex(@"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$");
    }

    [Test]
    public void ToGuidString_SameInteger_ReturnsConsistentGuid()
    {
        // Arrange
        const int value = 987653145;

        // Act
        string guid1 = value.ToGuidString();
        string guid2 = value.ToGuidString();

        // Assert
        guid1.Should().Be(guid2, because: "the same integer should always produce the same GUID");
    }

    [Test]
    public void ToGuidString_is_deterministic()
    {
        const int value = 987653145;

        string guid1 = value.ToGuidString();

        // Don't want this to change
        guid1.Should().Be("3ade6419-8d00-0650-65ff-4c5bcbd204a6");
    }

    [Test]
    public void ToGuidString_DifferentIntegers_ProduceDifferentGuids()
    {
        // Arrange
        const int value1 = 12345;
        const int value2 = 67890;

        // Act
        string guid1 = value1.ToGuidString();
        string guid2 = value2.ToGuidString();

        // Assert
        guid1.Should().NotBe(guid2, because: "different integers should generate different GUIDs");
    }

    [Test]
    public void ToGuidString_Zero_ShouldReturnValidGuid()
    {
        // Arrange
        const int value = 0;

        // Act
        string guidString = value.ToGuidString();

        // Assert
        guidString.Should().NotBeNullOrEmpty().And.MatchRegex(@"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$");
    }

    [Test]
    public void ToGuidString_MaxValue_ShouldReturnValidGuid()
    {
        // Arrange
        const int value = int.MaxValue;

        // Act
        string guidString = value.ToGuidString();

        // Assert
        guidString.Should().NotBeNullOrEmpty().And.MatchRegex(@"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$");
    }

    [Test]
    public void ToGuidString_MinValue_ShouldReturnValidGuid()
    {
        // Arrange
        const int value = int.MinValue;

        // Act
        string guidString = value.ToGuidString();

        // Assert
        guidString.Should().NotBeNullOrEmpty().And.MatchRegex(@"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$");
    }

    [Test]
    public async System.Threading.Tasks.ValueTask Pow10_supports_its_documented_upper_bound(CancellationToken cancellationToken)
    {
        await Assert.That(IntExtension.Pow10(28)).IsEqualTo(10000000000000000000000000000m);
    }

    [Test]
    public async System.Threading.Tasks.ValueTask Jitter_remains_representable_at_integer_boundaries(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 100; i++)
        {
            await Assert.That(int.MinValue.ApplyJitter(1.0, int.MaxValue)).IsLessThanOrEqualTo(0);
            await Assert.That(int.MaxValue.ApplyJitter(1.0, int.MaxValue)).IsGreaterThanOrEqualTo(0);
        }
    }

    [Test]
    public void Display_matches_invariant_grouping_at_digit_boundaries()
    {
        int[] values = [int.MinValue, int.MaxValue, 0, 999, 1_000, 9_999, 10_000, 99_999, 100_000, 999_999,
                        1_000_000, 10_000_000, 100_000_000, 999_999_999, 1_000_000_000];
        foreach (int value in values)
        {
            value.ToDisplay().Should().Be(value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture));
            if (value > 0)
                (-value).ToDisplay().Should().Be((-value).ToString("N0", System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    [Test]
    public void Display_pads_interior_and_final_groups()
    {
        1000000001.ToDisplay().Should().Be("1,000,000,001");
        (-1002003000).ToDisplay().Should().Be("-1,002,003,000");
        int.MinValue.ToDisplay().Should().Be("-2,147,483,648");
    }
}
