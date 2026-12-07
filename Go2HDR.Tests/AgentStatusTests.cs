using Go2HDR.Services;
using Xunit;

namespace Go2HDR.Tests;

public class AgentStatusTests
{
    [Theory]
    [InlineData(true, true, (byte)72)]
    [InlineData(true, false, (byte)0)]
    [InlineData(false, false, null)]
    public void StatusLineRoundTrips(bool available, bool active, byte? brightness)
    {
        var status = new AgentStatus(available, active, brightness);
        Assert.Equal(status, AgentStatus.Parse(status.ToLine()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("exit")]
    [InlineData("status 1 1")]
    [InlineData("status 1 1 101")]
    [InlineData("status 1 1 -2")]
    [InlineData("status a 1 50")]
    public void MalformedLinesAreIgnored(string line) => Assert.Null(AgentStatus.Parse(line));
}
