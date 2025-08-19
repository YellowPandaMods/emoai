using System;
using System.IO;
using MinecraftModelConverter.Models;
using MinecraftModelConverter.Converters;

namespace MinecraftModelConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: MinecraftModelConverter <input.bbmodel> <output_directory>");
                Console.WriteLine("  input.bbmodel - Blockbench model file");
                Console.WriteLine("  output_directory - Directory to save MonoGame model files");
                return;
            }

            string inputFile = args[0];
            string outputDirectory = args[1];

            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Error: Input file '{inputFile}' not found.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            try
            {
                var converter = new BlockbenchToMonoGameConverter();
                converter.Convert(inputFile, outputDirectory);
                Console.WriteLine($"Successfully converted '{inputFile}' to MonoGame format in '{outputDirectory}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during conversion: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
