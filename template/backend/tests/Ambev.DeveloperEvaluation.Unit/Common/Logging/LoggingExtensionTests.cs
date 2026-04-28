using Ambev.DeveloperEvaluation.Common.Logging;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Serilog.Events;
using Serilog.Parsing;
using System.Reflection;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Logging;

public class LoggingExtensionTests
{
    private static WebApplicationBuilder CreateBuilder()
    {
        return WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = "Ambev.DeveloperEvaluation.Unit",
            EnvironmentName = Environments.Development,
            ContentRootPath = Directory.GetCurrentDirectory()
        });
    }

    private static Func<LogEvent, bool> GetFilterPredicate()
    {
        var field = typeof(LoggingExtension).GetField("_filterPredicate", BindingFlags.NonPublic | BindingFlags.Static);
        field.Should().NotBeNull();

        var predicate = field!.GetValue(null);
        predicate.Should().BeAssignableTo<Func<LogEvent, bool>>();

        return (Func<LogEvent, bool>)predicate!;
    }

    private static LogEvent BuildLogEvent(LogEventLevel level, int? statusCode = null, string? path = null)
    {
        var properties = new List<LogEventProperty>();

        if (statusCode.HasValue)
        {
            properties.Add(new LogEventProperty("StatusCode", new ScalarValue(statusCode.Value)));
        }

        if (path is not null)
        {
            properties.Add(new LogEventProperty("Path", new ScalarValue(path)));
        }

        var messageTemplate = new MessageTemplateParser().Parse("Unit test log event");

        return new LogEvent(
            timestamp: DateTimeOffset.UtcNow,
            level: level,
            exception: null,
            messageTemplate: messageTemplate,
            properties: properties);
    }

    [Fact(DisplayName = "Given web application builder When adding default logging Then returns same builder instance")]
    public void AddDefaultLogging_ValidBuilder_ReturnsSameInstance()
    {
        var builder = CreateBuilder();

        var result = builder.AddDefaultLogging();

        result.Should().BeSameAs(builder);
    }

    [Fact(DisplayName = "Given configured builder When using default logging Then returns same application instance")]
    public void UseDefaultLogging_ConfiguredApp_ReturnsSameInstance()
    {
        var builder = CreateBuilder().AddDefaultLogging();
        var app = builder.Build();

        var result = app.UseDefaultLogging();

        result.Should().BeSameAs(app);
    }

    [Fact(DisplayName = "Given information log with status 200 on health path When evaluating filter Then returns true")]
    public void FilterPredicate_Information200Health_ReturnsTrue()
    {
        var predicate = GetFilterPredicate();
        var logEvent = BuildLogEvent(LogEventLevel.Information, statusCode: 200, path: "/health");

        var shouldExclude = predicate(logEvent);

        shouldExclude.Should().BeTrue();
    }

    [Fact(DisplayName = "Given information log with status 500 on health path When evaluating filter Then returns false")]
    public void FilterPredicate_Information500Health_ReturnsFalse()
    {
        var predicate = GetFilterPredicate();
        var logEvent = BuildLogEvent(LogEventLevel.Information, statusCode: 500, path: "/health");

        var shouldExclude = predicate(logEvent);

        shouldExclude.Should().BeFalse();
    }

    [Fact(DisplayName = "Given warning log on health path When evaluating filter Then returns true")]
    public void FilterPredicate_NonInformationLevel_ReturnsTrue()
    {
        var predicate = GetFilterPredicate();
        var logEvent = BuildLogEvent(LogEventLevel.Warning, statusCode: 500, path: "/health");

        var shouldExclude = predicate(logEvent);

        shouldExclude.Should().BeTrue();
    }
}
