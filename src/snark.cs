using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 3)
        {
            ShowHelp();
            return;
        }

        string command = args[0].ToLowerInvariant();

        try
        {
            if (command == "pack")
            {
                string sourceFolder = args[1];
                string binFilePath = args[2];

                if (!Directory.Exists(sourceFolder))
                {
                    Console.WriteLine($"Error: Source directory '{sourceFolder}' does not exist.");
                    return;
                }

                Console.WriteLine($"Packing '{sourceFolder}' into '{binFilePath}'...");
                PackFolder(sourceFolder, binFilePath);
                Console.WriteLine("Packing completed successfully!");
            }
            else if (command == "unpack")
            {
                string binFilePath = args[1];
                string restoreFolder = args[2];

                if (!File.Exists(binFilePath))
                {
                    Console.WriteLine($"Error: Binary file '{binFilePath}' does not exist.");
                    return;
                }

                Console.WriteLine($"Unpacking '{binFilePath}' into '{restoreFolder}'...");
                UnpackFile(binFilePath, restoreFolder);
                Console.WriteLine("Unpacking completed successfully!");
            }
            else
            {
                Console.WriteLine($"Unknown command: '{command}'");
                ShowHelp();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("snark (DDE2 support)");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  snark pack <source_folder> <output_file.bin>");
        Console.WriteLine("  snark unpack <input_file.bin> <destination_folder>");
    }

    public static void PackFolder(string sourceDir, string outputPath)
    {
        string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);

        using (FileStream fs = new FileStream(outputPath, FileMode.Create))
        using (BinaryWriter writer = new BinaryWriter(fs))
        {
            writer.Write(files.Length);

            foreach (string filePath in files)
            {
                string relativePath = Path.GetRelativePath(sourceDir, filePath);
                writer.Write(relativePath);

                byte[] fileBytes = File.ReadAllBytes(filePath);
                writer.Write(fileBytes.Length);
                writer.Write(fileBytes);
            }
        }
    }

    public static void UnpackFile(string inputPath, string outputDir)
    {
        using (FileStream fs = new FileStream(inputPath, FileMode.Open))
        using (BinaryReader reader = new BinaryReader(fs))
        {
            int fileCount = reader.ReadInt32();

            for (int i = 0; i < fileCount; i++)
            {
                string relativePath = reader.ReadString();
                string targetFilePath = Path.Combine(outputDir, relativePath);

                string targetDir = Path.GetDirectoryName(targetFilePath);
                if (!string.IsNullOrEmpty(targetDir) && !Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                int dataLength = reader.ReadInt32();
                byte[] fileBytes = reader.ReadBytes(dataLength);

                File.WriteAllBytes(targetFilePath, fileBytes);
            }
        }
    }
}