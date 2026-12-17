using System;
using System.Windows.Forms;
internal static class Launcher {
 [STAThread] private static void Main() { Native.SetProcessDPIAware(); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new AssistantForm()); }
}
