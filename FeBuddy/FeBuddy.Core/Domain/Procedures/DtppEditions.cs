using FeBuddy.Core.Domain.Airac;

namespace FeBuddy.Core.Domain.Procedures;

/// <summary>
/// Which d-TPP editions are 56-day editions and which are the 28-day mid-cycle "change notice"
/// editions between them.
/// </summary>
/// <remarks>
/// This is the FAA's fixed publication schedule: the two alternate, every AIRAC cycle, counted from
/// 2613, a 56-day edition effective 2026-12-24. A 28-day metafile flags every chart worked that
/// cycle <c>cn_flg</c> Y. A 56-day metafile carries those <c>cn_flg</c> Y records forward from the
/// previous mid-cycle, with only the deletions' <c>D</c> from 2613 on, and with their <c>A</c> and
/// <c>C</c> too before it.
/// </remarks>
public static class DtppEditions
{
	/// <summary>Days from one 56-day edition to the next: two AIRAC cycles.</summary>
	private const int DaysPerFiftySixDayEdition = 2 * AiracCycleResolver.DaysPerCycle;

	/// <summary>The effective date of 2613, the 56-day edition the schedule is counted from.</summary>
	private static readonly DateOnly FiftySixDayAnchor = new(2026, 12, 24);

	/// <summary>
	/// Whether the d-TPP edition effective on <paramref name="effectiveDate"/> is a 56-day edition:
	/// a whole, even number of 28-day cycles from 2613's effective date, before or after it.
	/// </summary>
	/// <param name="effectiveDate">The edition's effective date, e.g. 2026-12-24 for 2613.</param>
	/// <returns><see langword="true"/> for a 56-day edition (2609, 2611, 2613, 2702); <see langword="false"/> for a 28-day one (2610, 2612, 2701).</returns>
	public static bool IsFiftySixDay(DateOnly effectiveDate)
	{
		int days = effectiveDate.DayNumber - FiftySixDayAnchor.DayNumber;

		// Floor modulo: C#'s % keeps the sign, and an edition before the anchor is negative days from it.
		return (days % DaysPerFiftySixDayEdition + DaysPerFiftySixDayEdition) % DaysPerFiftySixDayEdition == 0;
	}
}
