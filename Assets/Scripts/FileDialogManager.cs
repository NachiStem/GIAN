public class FileDialogManager
{
    public static bool InDialog { get; private protected set; } = false;


    private static string[] ExpectedExt; 
    public static void OpenDialog(string WindowTitle, params string[] ExpectedExtensions)
    {
        if(InDialog) return;

        ExpectedExt = ExpectedExtensions;
        InDialog = true;
    }
}