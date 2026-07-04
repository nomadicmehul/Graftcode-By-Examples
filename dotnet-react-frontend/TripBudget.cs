namespace TripBudgetService;

// Use Case 1 backend — a plain C# class. No controllers, no REST routes, no OpenAPI.
// Any public method becomes remotely callable once hosted by the Graftcode Gateway,
// and installable as a typed Graft in any app (npm, NuGet, PyPI, …).
//
// Graftcode contract rules applied here:
//   - public STATIC method (stateless facade — result returns by value in one round-trip)
//   - SYNCHRONOUS (no async/Task on the public surface)
//   - simple types only (int, double) — no DateTime/Guid/collections on the signature.
//     Money is double, not decimal: JavaScript has a single number type, so a whole
//     number like 120 arrives as Int32 and the gateway won't widen Int32 -> Decimal.
//     double maps cleanly to/from a JS number, which is what every Graft caller sends.
public class TripBudget
{
    // Flat daily spend per traveler (meals, transit, activities), in USD.
    private const double DailySpendPerTraveler = 75d;

    // Estimate the all-in cost of a trip.
    //   nights      – number of nights
    //   nightlyRate – lodging price per night (USD)
    //   travelers   – number of people
    public static double EstimateTotal(int nights, double nightlyRate, int travelers)
    {
        double lodging = nights * nightlyRate;
        double spending = nights * DailySpendPerTraveler * travelers;
        return lodging + spending;
    }
}
