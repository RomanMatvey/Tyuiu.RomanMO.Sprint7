namespace Tyuiu.RomanMO.Sprint7.Project.V6;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormClinic_RMO());
    }
}
