using UniChristBackend.Services;
using Xunit;

namespace UniChristBackend.Tests;

public sealed class ParkingWindowTests
{
    [Theory]
    [InlineData(17, 29, 0, 23)] // 22:59 IST
    [InlineData(17, 30, 1, 0)]  // 23:00 IST
    [InlineData(18, 29, 1, 0)]  // 23:59 IST
    [InlineData(18, 30, 1, 1)]  // 00:00 IST on the next day
    public void SuggestedHourDoesNotShiftHistoryOrBookingLimits(int hour, int minute, int offset, int expectedHour)
    {
        var now = new DateTime(2026, 12, 31, hour, minute, 0, DateTimeKind.Utc);
        var dec31 = new DateOnly(2026, 12, 31);
        var today = hour == 18 && minute == 30 ? dec31.AddDays(1) : dec31;
        var suggested = ParkingReservationService.PageInterval(null, null, now);
        Assert.True(suggested.HasValue);
        Assert.Equal((dec31.AddDays(offset), expectedHour), suggested.GetValueOrDefault());
        Assert.True(ParkingReservationService.Valid(dec31.AddDays(offset), expectedHour, now));
        Assert.NotNull(ParkingReservationService.PageInterval(today.AddDays(-1), 0, now));
        Assert.False(ParkingReservationService.Valid(today.AddDays(-1), 0, now));
        Assert.Null(ParkingReservationService.PageInterval(today.AddDays(-2), 0, now));
        Assert.NotNull(ParkingReservationService.PageInterval(today.AddDays(30), 23, now));
        Assert.Null(ParkingReservationService.PageInterval(today.AddDays(31), 0, now));
        Assert.Null(ParkingReservationService.PageInterval(today, 24, now));
    }
}
