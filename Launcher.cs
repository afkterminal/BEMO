using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;

internal static class Launcher
{
    [STAThread]
    private static void Main()
    {
        try
        {
            byte[] arena;
            using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("VectorRange.index.html"))
            {
                if (resource == null) throw new InvalidOperationException("The embedded arena is missing. Rebuild VectorRange.exe.");
                using (MemoryStream buffer = new MemoryStream())
                {
                    resource.CopyTo(buffer);
                    arena = buffer.ToArray();
                }
            }

            string version;
            using (SHA256 hash = SHA256.Create())
                version = BitConverter.ToString(hash.ComputeHash(arena)).Replace("-", "");

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VectorRange", version);
            Directory.CreateDirectory(folder);
            string page = Path.Combine(folder, "index.html");
            File.WriteAllBytes(page, arena);
            Process.Start(new ProcessStartInfo(new Uri(page).AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception error)
        {
            MessageBox.Show("Vector Range could not start.\n\n" + error.Message,
                "Vector Range", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
