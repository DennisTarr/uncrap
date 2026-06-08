using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void PrintUsage()
    {
        Console.WriteLine("Usage: uncrap.exe <path> <search_string> [replace_string] [/r] [/d]");
        Console.WriteLine();
        Console.WriteLine("Arguments:");
        Console.WriteLine("  <path>            Directory to scan for matching files.");
        Console.WriteLine("  <search_string>   Substring to find in filenames (case-insensitive).");
        Console.WriteLine("  [replace_string]  Optional: replacement string. If omitted, the search");
        Console.WriteLine("                      string is simply removed from the filename.");
        Console.WriteLine();
        Console.WriteLine("Switches:");
        Console.WriteLine("  /r                Process recursively (include subdirectories).");
        Console.WriteLine("                      Without this switch, only files directly in <path>");
        Console.WriteLine("                      are processed.");
        Console.WriteLine("  /d                Also rename directories whose names contain the");
        Console.WriteLine("                      search string. Without this switch, directories");
        Console.WriteLine("                      are left untouched.");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  uncrap.exe C:\\temp 2025");
        Console.WriteLine("    Removes '2025' from filenames in C:\\temp (non-recursive, files only).");
        Console.WriteLine("  uncrap.exe C:\\temp _backup .bak /r");
        Console.WriteLine("    Replaces '_backup' with '.bak' in all subdirectories, files only.");
        Console.WriteLine("  uncrap.exe C:\\temp old new /r /d");
        Console.WriteLine("    Recursively renames both files and directories.");
    }

    static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 1;
        }

        // Parse arguments: only /r and /d are switches; everything else is positional
        bool recursive = false;
        bool renameDirs = false;
        var positional = new List<string>();

        foreach (string arg in args)
        {
            string upper = arg.ToUpperInvariant();
            if (upper == "/R")
                recursive = true;
            else if (upper == "/D")
                renameDirs = true;
            else if (arg.StartsWith("/"))
            {
                Console.Error.WriteLine($"Unknown switch: {arg}");
                PrintUsage();
                return 1;
            }
            else
            {
                positional.Add(arg);
            }
        }

        if (positional.Count < 2)
        {
            PrintUsage();
            return 1;
        }

        string path = positional[0];
        string search = positional[1];
        string replace = positional.Count > 2 ? positional[2] : string.Empty;

        // Validate path
        if (!Directory.Exists(path))
        {
            Console.Error.WriteLine($"ERROR: Path does not exist: {path}");
            return 2;
        }

        if (search.Length == 0)
        {
            Console.Error.WriteLine("ERROR: Search string cannot be empty.");
            return 2;
        }

        int renamed = 0, skipped = 0;
        SearchOption fileSearch = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

        if (renameDirs)
        {
            // Process directories deepest-first so we don't break nested paths
            string[] dirs = Directory.GetDirectories(path, "*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
            Array.Sort(dirs, (a, b) => b.Length.CompareTo(a.Length));

            foreach (string dir in dirs)
            {
                string name = Path.GetFileName(dir);
                if (!name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    continue;

                string newName = name.Replace(search, replace);
                if (newName == name || string.IsNullOrEmpty(newName.Trim('.', ' ')))
                    continue;

                string parent = Path.GetDirectoryName(dir);
                string newDir = Path.Combine(parent, newName);

                if (Directory.Exists(newDir) || File.Exists(newDir))
                {
                    Console.WriteLine($"SKIP: {dir} -> target exists: {newDir}");
                    skipped++;
                    continue;
                }

                try
                {
                    Directory.Move(dir, newDir);
                    Console.WriteLine($"RENAMED DIR: {dir} -> {newDir}");
                    renamed++;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"ERROR: {dir}: {ex.Message}");
                }
            }
        }

        // Process files
        string[] files = Directory.GetFiles(path, "*", fileSearch);

        foreach (string file in files)
        {
            string name = Path.GetFileName(file);
            if (!name.Contains(search, StringComparison.OrdinalIgnoreCase))
                continue;

            string newName = name.Replace(search, replace);
            if (newName == name || string.IsNullOrEmpty(newName.Trim('.', ' ')))
                continue;

            string dir = Path.GetDirectoryName(file);
            string newFile = Path.Combine(dir, newName);

            if (File.Exists(newFile) || Directory.Exists(newFile))
            {
                Console.WriteLine($"SKIP: {file} -> target exists: {newFile}");
                skipped++;
                continue;
            }

            try
            {
                File.Move(file, newFile);
                Console.WriteLine($"RENAMED: {file} -> {newFile}");
                renamed++;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"ERROR: {file}: {ex.Message}");
            }
        }

        Console.WriteLine($"\nDone. {renamed} renamed, {skipped} skipped.");
        return 0;
    }
}
