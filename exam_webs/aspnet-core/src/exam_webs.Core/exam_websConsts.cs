using exam_webs.Debugging;

namespace exam_webs;

public class exam_websConsts
{
    public const string LocalizationSourceName = "exam_webs";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "818c6e757f80423d88f15dfc7261981a";
}
