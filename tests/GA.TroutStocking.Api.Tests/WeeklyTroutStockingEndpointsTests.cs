using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace GA.TroutStocking.Api.Tests;

public sealed class WeeklyTroutStockingEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public WeeklyTroutStockingEndpointsTests(CustomWebApplicationFactory factory)
        => _client = factory.CreateClient();

    [Fact]
    public async Task GetAll_Returns200_AndSorted()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        response.Content.Headers.ContentType?.MediaType
            .Should().StartWith("application/json");

        var raw = await response.Content.ReadAsStringAsync();

        var payload = await response.Content.ReadFromJsonAsync<List<WeeklyTroutStockingDtoContract>>();

        payload.Should().NotBeNull($"Response body was: {raw}");

        // Repository sorts by StockingDate DESC, then WaterBody ASC.
        //payload!.Select(x => x.Id).Should().ContainInOrder((short)1, (short)2, (short)3);
        payload!.Select(x => x.Id).Should().ContainInOrder((short)3, (short)4, (short)2, (short)1);
    }

    [Fact]
    public async Task GetLatestReport_Returns200_OnlyLatestReport_SortedByWaterBody()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking/latest-report");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<List<WeeklyTroutStockingDtoContract>>();
        payload.Should().NotBeNull();

        var items = payload ?? throw new Xunit.Sdk.XunitException("Response payload was null.");

        items.Should().HaveCount(2);
        items.Select(x => x.WaterBody).Should().ContainInOrder("E", "F");
    }

    [Fact]
    public async Task Search_InvalidDate_Returns400_ProblemDetails()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking/search?date=not-a-date");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Dates_Returns200_UniqueSortedDesc()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking/dates");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<List<DateOnly>>();
        payload.Should().ContainInOrder(
            new DateOnly(2026, 2, 18), 
            new DateOnly(2026, 2, 16),
            new DateOnly(2026, 1, 3), 
            new DateOnly(2026, 1, 2), 
            new DateOnly(2026, 1, 1)
        );
    }

    [Fact]
    public async Task Counties_Returns200_UniqueSortedAsc()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking/counties");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<List<string>>();
        payload.Should().ContainInOrder("Cherokee", "Fulton");
    }

    [Fact]
    public async Task WaterBodies_Returns200_UniqueSortedAsc()
    {
        var response = await _client.GetAsync("/api/weeklytroutstocking/waterbodies");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<List<string>>();
        payload.Should().ContainInOrder("A", "B", "C", "D");
    }

    private sealed class WeeklyTroutStockingDtoContract
    {
        public short Id { get; set; }

        public string ReportDates { get; set; } = string.Empty;

        public DateOnly StockingDate { get; set; }

        public string County { get; set; } = string.Empty;

        public string WaterBody { get; set; } = string.Empty;

        public string? WaterBodyType { get; set; }

        public string? Comments { get; set; }
    }
}