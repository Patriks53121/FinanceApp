namespace Mobile;

/// <summary>
/// Android 17+ runtime permission for connecting to local-network addresses
/// (e.g. 10.0.2.2 = the PC when running in the emulator). Without it, connections
/// to those addresses are silently dropped and HttpClient hangs until its timeout.
/// Usage: await Permissions.RequestAsync&lt;LocalNetworkPermission&gt;();
/// </summary>
public class LocalNetworkPermission : Permissions.BasePlatformPermission
{
    public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
        OperatingSystem.IsAndroidVersionAtLeast(37)
            ? [("android.permission.ACCESS_LOCAL_NETWORK", true)]
            : [];
}
