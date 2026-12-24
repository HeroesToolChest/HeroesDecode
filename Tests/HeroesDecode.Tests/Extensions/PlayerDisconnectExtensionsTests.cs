namespace HeroesDecode.Tests.Extensions;

[TestClass]
public class PlayerDisconnectExtensionsTests
{
    [TestMethod]
    [DataRow(null, "unknown")]
    [DataRow(0, "intentional")]
    [DataRow(11, "disconnect")]
    [DataRow(12, "disconnect")]
    [DataRow(5, "unknown (5)")]
    public void LeaveReasonTest(int? leaveReason, string expected)
    {
        PlayerDisconnect playerDisconnect = new() { LeaveReason = leaveReason };

        Assert.AreEqual(expected, playerDisconnect.ToDecodePlayerDisconnect().LeaveReason);
    }

    [TestMethod]
    public void TimesTest()
    {
        PlayerDisconnect playerDisconnect = new() { From = TimeSpan.FromMinutes(2), To = TimeSpan.FromMinutes(3) };

        DecodePlayerDisconnect result = playerDisconnect.ToDecodePlayerDisconnect();

        Assert.AreEqual(TimeSpan.FromMinutes(2), result.DisconnectTime);
        Assert.AreEqual(TimeSpan.FromMinutes(3), result.RejoinTime);
    }

    [TestMethod]
    public void NeverRejoinedTest()
    {
        PlayerDisconnect playerDisconnect = new() { From = TimeSpan.FromMinutes(2) };

        Assert.IsNull(playerDisconnect.ToDecodePlayerDisconnect().RejoinTime);
    }
}