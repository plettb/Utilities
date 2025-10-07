using System;
using System.IO;

namespace CleanObjBin
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                bool doRecurse = false;
                bool gotRecurse = false;
                foreach (var arg in args)
                {
                    if ((arg.Equals(@"/s", StringComparison.CurrentCultureIgnoreCase)) ||
                        (arg.Equals(@"-s", StringComparison.CurrentCultureIgnoreCase)))
                    {
                        if (gotRecurse)
                            throw new Exception("You can't ask for subdirectories more than once!");
                        gotRecurse = true;
                        doRecurse = true;
                    }
                    else if (arg.Equals(@"/?", StringComparison.CurrentCultureIgnoreCase))
                    {
                        throw new Exception("Possible arguments:" + Environment.NewLine + "  '/s' to recurse subdirectories" + Environment.NewLine + "  a list of extensions (will accept a semi-colon separator for multiple extensions");
                    }
                }

                RecurseFolders(@".", doRecurse ? int.MaxValue : 1, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void RecurseFolders(string path, int maxDepth, int currentDepth)
        {
            var tempCurrentDepth = currentDepth + 1;
            var folders = Directory.GetDirectories(path);
            foreach (var folder in folders)
            {
                var fullPath = Path.GetFullPath(folder);
                var justFolderName = Path.GetFileName(fullPath);
                if (justFolderName.Equals("obj", StringComparison.CurrentCultureIgnoreCase) || justFolderName.Equals("bin", StringComparison.CurrentCultureIgnoreCase))
                {
                    Console.WriteLine($"Deleting {fullPath}");
                    try
                    {
                        Directory.Delete(fullPath, true);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"***** - {ex.Message}");
                    }
                }
                else if (!justFolderName.Equals(".vs", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (tempCurrentDepth <= maxDepth)
                    {
                        RecurseFolders(fullPath, maxDepth, tempCurrentDepth);
                    }
                }
            }
        }
    }
}
