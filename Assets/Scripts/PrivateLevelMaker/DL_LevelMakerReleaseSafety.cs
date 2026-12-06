using System;

// This project is an offline authoring tool. This policy has no preference or
// session switch: stopping a test must never re-enable the copied game client.
public static class DL_LevelMakerReleaseSafety
{
    public const string ProjectIdentity = "DragonLandLevelMaker:offline-authoring:v1";
    public static bool AuthoringOnly { get { return true; } }

    public static string LocalFile(string location, string operation)
    {
        RequireLocalFile(location, operation);
        return location;
    }

    public static void RequireLocalFile(string location, string operation)
    {
        Uri uri;
        if (!Uri.TryCreate(location, UriKind.Absolute, out uri) || !uri.IsFile ||
            uri.IsUnc || !String.IsNullOrEmpty(uri.Host))
            RejectNetwork(operation);
    }

    public static void RejectNetwork(string operation)
    {
        // Never include a URL, query string, account identifier or token here.
        throw new InvalidOperationException("[Level Maker] Network access is disabled: " + operation);
    }
}
