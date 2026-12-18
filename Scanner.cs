using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()      // Menu
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("---------------");
            Console.SetCursorPosition(4, 1);
            Console.WriteLine("SCANNER");
            Console.SetCursorPosition(0, 2);
            Console.WriteLine("---------------");

            Console.SetCursorPosition(0, 4);
            Console.WriteLine("[1] Quick Scan");
            Console.SetCursorPosition(0, 5);
            Console.WriteLine("[2] Full Scan");
            Console.SetCursorPosition(0, 6);
            Console.WriteLine("[3] Custom Scan");
            Console.SetCursorPosition(0, 7);
            Console.WriteLine("[4] Look for specific files");
            Console.SetCursorPosition(0, 8);
            Console.WriteLine("[5] Information");
            Console.SetCursorPosition(0, 9);
            Console.WriteLine("[6] Exit");

            Console.SetCursorPosition(0, 10);
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ExecuteQuickScan();
            }
            else if (choice == "2")
            {
                ExecuteFullScan();
            }
            else if (choice == "3")
            {
                ExecuteCustomScan();
            }
            else if (choice == "4")
            {
                LookForSpecificFiles();
            }
            else if (choice == "5")          // Information Page
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("This scanner is designed to detect suspicious files on your system.");
                Console.WriteLine("It scans folders for files that may contain malicious content.");
                Console.WriteLine("This scanner only checks file information and does not inspect inside the file.");
                Console.WriteLine("Please note that this is just a scanner and every suspicious file does not mean that it is a malware.");
                Console.WriteLine("Always check the detected files before taking any action.");
                Console.WriteLine("You can change the names in the SuspiciousWordsOrExtensions method to add or remove words and extensions that you want to scan for.");
                Console.WriteLine("Yellow means low risk and red means high risk.");
                Console.WriteLine("Note: Custom-Scan only scans the selected folder and does not scan subfolders.");
                Console.SetCursorPosition(0, 10);
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.ReadKey();
            }

            else if (choice == "6")
            {
                break;
            }
        }
    }

    static void ExecuteQuickScan()          // Quick-Scan
    {
        bool suspiciousFile = false;

        Console.Clear();

        List<string> criticalFolders = new List<string>             // List of folders to scan
        {
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Path.GetTempPath(),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };

        foreach (string folder in criticalFolders)
        {
            if (!Directory.Exists(folder))
            {
                continue;
            }

            Console.WriteLine($"Scanning {folder}...");
            System.Threading.Thread.Sleep(500);

            try
            {
                string[] filePaths = Directory.GetFiles(folder);

                foreach (string filePath in filePaths)             // Checks and gives danger level to files
                {
                    int danger = 0;

                    danger += SuspiciousWordsOrExtensions(filePath);

                    danger += DoubleExtension(filePath);

                    if (OddOrIrregular(filePath))
                    {
                        danger++;
                    }


                    if (danger == 1)
                    {
                        suspiciousFile = true;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(filePath);                   // Gives colour to the file based on danger level
                        System.Threading.Thread.Sleep(50);
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                    else if (danger > 1)
                    {
                        suspiciousFile = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(filePath);
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                }
            }
            catch (UnauthorizedAccessException)             // Skips folders that aren't accessible
            {
                Console.WriteLine("Skipping unauthorized folder: " + folder);
            }
            catch (IOException)
            {
                Console.WriteLine(
                    "Skipping unavailable folder: " + folder);
            }
        }
        if (!suspiciousFile)
        {
            Console.WriteLine("No suspicious files found.");
        }
        Console.WriteLine("Scan completed.");
        Console.WriteLine("Press any key to return to the main menu...");
        Console.ReadKey();
    }

    static void ExecuteFullScan()         // Full-Scan
    {
        bool suspiciousFile = false;
        Console.Clear();
        List<string> criticalFolders = new List<string>
        {
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Path.GetTempPath(),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonMusic),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonVideos),
            Environment.GetFolderPath(Environment.SpecialFolder.Favorites),
            Environment.GetFolderPath(Environment.SpecialFolder.Recent),
            Environment.GetFolderPath(Environment.SpecialFolder.SendTo),
            Environment.GetFolderPath(Environment.SpecialFolder.Templates),
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            Environment.GetFolderPath(Environment.SpecialFolder.AdminTools),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonAdminTools)
        };

        foreach (string folder in criticalFolders)
        {
            if (!Directory.Exists(folder))
            {
                continue;
            }

            Console.WriteLine($"Scanning {folder}...");
            System.Threading.Thread.Sleep(500);

            try
            {
                string[] filePaths = Directory.GetFiles(folder);

                foreach (string filePath in filePaths)
                {
                    int danger = 0;

                    danger += SuspiciousWordsOrExtensions(filePath);

                    danger += DoubleExtension(filePath);

                    if (OddOrIrregular(filePath))
                    {
                        danger++;
                    }

                    if (danger == 1)
                    {
                        suspiciousFile = true;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(filePath);
                        System.Threading.Thread.Sleep(50);
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                    if (danger > 1)
                    {
                        suspiciousFile = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(filePath);
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Skipping unauthorized folder: " + folder);
            }
            catch (IOException)
            {
                Console.WriteLine("Skipping unavailable folder: " + folder);
            }
        }
        if (!suspiciousFile)
        {
            Console.WriteLine("No suspicious files found.");
        }
        Console.WriteLine("Scan completed.");
        Console.WriteLine("Press any key to return to the main menu...");
        Console.ReadKey();
    }

    static void ExecuteCustomScan()         // Custom-Scan
    {
        Console.Clear();

        bool suspiciousFile = false;

        using (var dialog = new FolderBrowserDialog())         // Opens expolerer to select folder to scan
        {
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK && !string.IsNullOrEmpty(dialog.SelectedPath))
            {
                string selectedFolder = dialog.SelectedPath;
                if (Directory.Exists(selectedFolder))
                {
                    Console.WriteLine($"Scanning {selectedFolder}...");
                    System.Threading.Thread.Sleep(500);

                    try
                    {
                        string[] filePaths = Directory.GetFiles(selectedFolder);

                        foreach (string filePath in filePaths)
                        {
                            int danger = 0;

                            danger += SuspiciousWordsOrExtensions(filePath);

                            danger += DoubleExtension(filePath);

                            if (OddOrIrregular(filePath))
                            {
                                danger++;   
                            }

                            if (danger == 1)
                            {
                                suspiciousFile = true;
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine(filePath);
                                System.Threading.Thread.Sleep(50);
                                Console.ForegroundColor = ConsoleColor.Blue;
                            }
                            else if (danger > 1)
                            {
                                suspiciousFile = true;
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine(filePath);
                                Console.ForegroundColor = ConsoleColor.Blue;
                            }
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine("Skipping unauthorized folder: " + selectedFolder);
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("Skipping unavailable folder: " + selectedFolder);
                    }
                }
            }
        }
        Console.WriteLine("Scan completed.");
        if (suspiciousFile == false)
        {
            Console.WriteLine("No suspicious files found.");
        }
        Console.WriteLine("Press any key to return to the main menu...");
        Console.ReadKey();
    }


    static void LookForSpecificFiles()
    {
        Console.Clear();
        Console.WriteLine("Enter or drag the file to scan: ");
        string filePath = Console.ReadLine().Trim('"');         // Reads the file path from the user and removes any surrounding quotes

        if (string.IsNullOrWhiteSpace(filePath))
        {
            Console.WriteLine("No file entered. Press any key to return to the main menu...");
            Console.ReadKey();
            return;
        }
        else if (!File.Exists(filePath))
        {
            Console.WriteLine("File does not exist. Press any key to return to the main menu...");
            Console.ReadKey();
            return;
        }

                int danger = 0;

                danger += SuspiciousWordsOrExtensions(filePath);

                danger += DoubleExtension(filePath);

                if (OddOrIrregular(filePath))
                {
                    danger++;
                }


                if (danger == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(filePath);
                    Console.ForegroundColor = ConsoleColor.Blue;
                }
                else if (danger > 1)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(filePath);
                    Console.ForegroundColor = ConsoleColor.Blue;
                }

                    Console.WriteLine("Scan completed.");
                    Console.WriteLine("Press any key to return to the main menu...");
                    Console.ReadKey();
    }


    static int SuspiciousWordsOrExtensions(string filePath)         // Lists the words and extensions that may be a malware
    {
        string fileName = Path.GetFileName(filePath);

         if (fileName.Contains(".http", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains(".crypto", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains(".locked", StringComparison.OrdinalIgnoreCase))
         {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Suspicious file found. Reason: File name contains suspicious words or extensions:");
            Console.ForegroundColor = ConsoleColor.Blue;
            return 2;
         }

         if (fileName.Contains("AutoOpen", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains("vba", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains("shell", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains("exec", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains("macro", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains(".7z", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains(".chm", StringComparison.OrdinalIgnoreCase)
            || fileName.Contains(".hta", StringComparison.OrdinalIgnoreCase))
         {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Suspicious file found. Reason: File name contains suspicious words or extensions:");
            Console.ForegroundColor = ConsoleColor.Blue;
            return 1;
         }

         return 0;
    }

    static bool OddOrIrregular(string filePath)          // Lists the odd or irregular files that may be a malware
    {
        FileInfo fileInfo = new FileInfo(filePath);
        if (fileInfo.Length > 100000000000)
            {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Suspicious file found. Reason: File is suspiciously big:");
            Console.ForegroundColor = ConsoleColor.Blue;
            return true;
        }

        if (fileInfo.CreationTimeUtc.Year < 2000)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Suspicious file found. Reason: File is too old:");
            Console.ForegroundColor = ConsoleColor.Blue;
            return true;
        }

        return false;
    }

    static int DoubleExtension(string filePath)         // Lists the double extensions
    {
            string fileName = Path.GetFileName(filePath);

      
               if (fileName.EndsWith(".pdf.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".doc.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".docx.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".jpg.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".png.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".txt.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".zip.exe", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".pdf.scr", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".pdf.cmd", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".png.cmd", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".docx.cmd", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".jpg.scr", StringComparison.OrdinalIgnoreCase))
               {

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Suspicious file found. Reason: File has double extension:");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    return 2;
               }
            return 0;
    }
}

