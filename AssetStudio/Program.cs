using System;
using System.Windows.Forms;



namespace AssetStudio
{
  static class Program
  {
    [System.Runtime.InteropServices.DllImport( "user32.dll" )]
    private static extern bool SetProcessDPIAware();

    /// <summary>
    /// Der Haupteinstiegspunkt für die Anwendung.
    /// </summary>
    [STAThread]
    static void Main()
    {
      SetProcessDPIAware();
      Application.EnableVisualStyles();
      Application.SetHighDpiMode( HighDpiMode.SystemAware );
      Application.SetCompatibleTextRenderingDefault( false );
      Application.Run( new FormAssetStudio() );
    }
  }
}
