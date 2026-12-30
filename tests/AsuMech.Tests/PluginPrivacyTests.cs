namespace AsuMech.Tests;

public class PluginPrivacyTests
{
    [Test]
    public void HttpRequestsAreLimitedToReviewedDownloadsAndRelayStatus()
    {
        var failures = new List<string>();
        foreach (var (method, _, target) in PluginIL.Build.Calls())
        {
            if (target.DeclaringType.FullName is not ("System.Net.Http.HttpClient" or "System.Net.Http.HttpMessageInvoker")) continue;
            if (target.Name == ".ctor" || target.Name.StartsWith("set_") || target.Name == "Dispose") continue;
            var owner = PluginIL.Owner(method);
            if (target.Name == "get_DefaultRequestHeaders" && owner == "AsuMech.Core.Native.Implementations.Interop.OpcodeUpdater::DownloadOpcodes") continue;
            if (target.Name is "GetAsync" or "GetStringAsync" && owner is
                "AsuMech.Core.Native.Implementations.Interop.OpcodeUpdater::FetchFile" or
                "AsuMech.Core.Native.Implementations.Interop.OpcodeUpdater::CommunityZoneDown" or
                "AsuMech.Core.Native.Implementations.Interop.OpcodeUpdater::LatestPublishedFor" or
                "AsuMech.Multiplayer.RelayClient::FetchInfoAsync" or
                "AsuMech.Learn.Tools.DataminingSheet::FetchAsync") continue;
            failures.Add($"{owner} calls {target.Name}");
        }
        Assert.That(failures, Is.Empty);
    }

    [Test]
    public void OldRecordingPreferencesAreDiscarded()
    {
        var config = Newtonsoft.Json.JsonConvert.DeserializeObject<Configuration>(
            """{"UploadRecordings":true,"RecordAlwaysTerritories":[1122],"RecordingsRelayToken":"retired-secret","LessonVotes":{"test":1}}""")!;
        var saved = Newtonsoft.Json.JsonConvert.SerializeObject(config);
        Assert.That(saved, Does.Not.Contain("UploadRecordings").And.Not.Contain("RecordAlwaysTerritories")
            .And.Not.Contain("retired-secret").And.Not.Contain("LessonVotes"));
    }
}
