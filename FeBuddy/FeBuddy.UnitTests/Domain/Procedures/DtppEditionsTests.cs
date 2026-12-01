using System.Globalization;

using FeBuddy.Core.Domain.Procedures;

namespace FeBuddy.UnitTests.Domain.Procedures;

/// <summary>
/// Covers <see cref="DtppEditions.IsFiftySixDay"/>: the FAA's fixed schedule of 56-day d-TPP editions
/// and the 28-day mid-cycle editions between them, counted from 2613 (2026-12-24), before and after it.
/// </summary>
public sealed class DtppEditionsTests
{
	private static readonly DateOnly Edition2613 = new(2026, 12, 24);

	[Theory]
	[InlineData("2026-08-06", false)] // 2608
	[InlineData("2026-09-03", true)] // 2609
	[InlineData("2026-11-26", false)] // 2612
	[InlineData("2026-12-24", true)] // 2613
	[InlineData("2027-01-21", false)] // 2701
	[InlineData("2027-02-18", true)] // 2702
	public void each_cycle_is_the_edition_the_faa_publishes_for_it(string effectiveDate, bool isFiftySixDay)
	{
		Assert.Equal(isFiftySixDay, DtppEditions.IsFiftySixDay(DateOnly.Parse(effectiveDate, CultureInfo.InvariantCulture)));
	}

	[Theory]
	[InlineData(-400, true)]
	[InlineData(-401, false)]
	[InlineData(600, true)]
	[InlineData(601, false)]
	public void the_schedule_holds_far_before_and_after_2613(int cyclesFrom2613, bool isFiftySixDay)
	{
		Assert.Equal(isFiftySixDay, DtppEditions.IsFiftySixDay(Edition2613.AddDays(cyclesFrom2613 * 28)));
	}

	[Fact]
	public void a_date_between_cycles_is_never_a_fifty_six_day_edition()
	{
		Assert.False(DtppEditions.IsFiftySixDay(Edition2613.AddDays(1)));
		Assert.False(DtppEditions.IsFiftySixDay(Edition2613.AddDays(-55)));
	}
}
