using Xunit;

namespace CampusEvents.Tests;

public class CiFailureGateTests
{
    [Fact]
    public void IntentionalFailure()
    {
        Assert.True(false);
    }
}
