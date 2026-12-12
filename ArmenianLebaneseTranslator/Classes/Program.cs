using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using ArmenianLebaneseTranslator.Forms;
using Newtonsoft.Json;

namespace ArmenianLebaneseTranslator
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var instance = new Mutex(true, "ArmenianLebaneseTranslator.Desktop", out bool first))
            {
                if (!first)
                {
                    MessageBox.Show("Armenian to Lebanese is already open.");
                    return;
                }

                try
                {
                    string root = AppDomain.CurrentDomain.BaseDirectory;
                    var project = Directory.GetParent(root.TrimEnd(Path.DirectorySeparatorChar))?.Parent;
                    if (project != null && File.Exists(Path.Combine(project.FullName, "ArmenianLebaneseTranslator.csproj")))
                        root = project.FullName;
                    string legacy = Path.Combine(root, "bin", "Debug", "Users.csv");
                    if (!File.Exists(legacy)) legacy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users.csv");
                    var store = new ProfileStore(Path.Combine(root, "Data"), legacy);
                    Application.Run(new Login_Form(store));
                }
                catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("The local profiles could not be loaded. Check the Data folder and try again.",
                        "Armenian to Lebanese", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
