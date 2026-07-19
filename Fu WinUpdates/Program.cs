//using System.Reflection;
using System.Security.Principal;

namespace Fu_WinUpdates
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (!IsAdmin())
            {
                MessageBox.Show("Please run this app as Administrator.", "Admin required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Included dll
            //EmbeddedAssembly.Load("Fu_WinUpdates.Resources.ReaLTaiizor.zip", "ReaLTaiizor.dll");
            //#pragma warning disable CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
            //AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(Program.CurrentDomain_AssemblyResolve);
            //#pragma warning restore CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        //
        // DLL Resolver
        //
        //private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        //{
        //    return EmbeddedAssembly.Get(args.Name);
        //}
        //
        // End
        //

        // Check if the app is running as administrator
        static bool IsAdmin()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}