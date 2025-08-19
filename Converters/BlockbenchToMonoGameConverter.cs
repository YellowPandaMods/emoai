using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using MinecraftModelConverter.Models;
using System.Collections.Generic;

namespace MinecraftModelConverter.Converters
{
    public class BlockbenchToMonoGameConverter
    {
        public void Convert(string inputFilePath, string outputDirectory)
        {
            Console.WriteLine($"Loading Blockbench model from: {inputFilePath}");
            
            // Load and parse the Blockbench model
            var json = File.ReadAllText(inputFilePath);
            var blockbenchModel = JsonConvert.DeserializeObject<BlockbenchModel>(json);
            
            if (blockbenchModel == null)
            {
                throw new Exception("Failed to parse Blockbench model file");
            }

            Console.WriteLine($"Loaded model '{blockbenchModel.Name}' with {blockbenchModel.Elements.Count} elements");

            // Convert to MonoGame format
            var monoGameModel = ConvertModel(blockbenchModel);

            // Save the model files
            SaveModel(monoGameModel, outputDirectory);

            Console.WriteLine($"Conversion completed successfully");
        }

        private MonoGameModel ConvertModel(BlockbenchModel blockbenchModel)
        {
            var monoGameModel = new MonoGameModel
            {
                Name = string.IsNullOrEmpty(blockbenchModel.Name) ? "MinecraftModel" : blockbenchModel.Name
            };

            // Convert textures
            foreach (var texture in blockbenchModel.Textures)
            {
                if (!string.IsNullOrEmpty(texture.RelativePath))
                {
                    monoGameModel.TexturePaths.Add(texture.RelativePath);
                }
                else if (!string.IsNullOrEmpty(texture.Name))
                {
                    monoGameModel.TexturePaths.Add(texture.Name + ".png");
                }
            }

            // Group elements by texture to create separate meshes
            var elementsByTexture = new Dictionary<int, List<BlockbenchElement>>();
            
            foreach (var element in blockbenchModel.Elements)
            {
                // Find the primary texture used by this element
                int primaryTexture = GetPrimaryTextureIndex(element);
                
                if (!elementsByTexture.ContainsKey(primaryTexture))
                {
                    elementsByTexture[primaryTexture] = new List<BlockbenchElement>();
                }
                
                elementsByTexture[primaryTexture].Add(element);
            }

            // Create a mesh for each texture
            foreach (var kvp in elementsByTexture)
            {
                var textureIndex = kvp.Key;
                var elements = kvp.Value;
                
                var mesh = new MonoGameMesh
                {
                    Name = $"Mesh_Texture_{textureIndex}",
                    TextureIndex = textureIndex
                };

                int vertexCount = 0;
                
                foreach (var element in elements)
                {
                    ConvertElement(element, mesh, vertexCount);
                    
                    // Each cube can have up to 6 faces * 4 vertices = 24 vertices maximum
                    vertexCount = mesh.Vertices.Count;
                }

                monoGameModel.Meshes.Add(mesh);
            }

            return monoGameModel;
        }

        private int GetPrimaryTextureIndex(BlockbenchElement element)
        {
            // Return the texture index from the first available face
            var faces = new[] { element.Faces.North, element.Faces.East, element.Faces.South, 
                              element.Faces.West, element.Faces.Up, element.Faces.Down };
            
            foreach (var face in faces)
            {
                if (face != null)
                {
                    return face.Texture;
                }
            }
            
            return 0; // Default to first texture
        }

        private void ConvertElement(BlockbenchElement element, MonoGameMesh mesh, int baseVertexIndex)
        {
            if (element.From.Count != 3 || element.To.Count != 3)
            {
                Console.WriteLine($"Warning: Element '{element.Name}' has invalid dimensions, skipping");
                return;
            }

            // Convert Blockbench coordinates to MonoGame coordinates
            // Blockbench uses different coordinate system, may need adjustment
            var from = new Vector3(element.From[0], element.From[1], element.From[2]);
            var to = new Vector3(element.To[0], element.To[1], element.To[2]);

            // Convert from Blockbench pixel units to world units (typically divide by 16)
            from /= 16.0f;
            to /= 16.0f;

            // Add the cube to the mesh
            mesh.AddCube(from, to, element.Faces, baseVertexIndex);
        }

        private void SaveModel(MonoGameModel model, string outputDirectory)
        {
            // Create model data file (C# class)
            var modelClassName = SanitizeClassName(model.Name);
            var modelFilePath = Path.Combine(outputDirectory, $"{modelClassName}.cs");
            
            GenerateModelClass(model, modelClassName, modelFilePath);
            
            // Create a simple data file for runtime loading (JSON format)
            var dataFilePath = Path.Combine(outputDirectory, $"{model.Name}_data.json");
            GenerateModelDataFile(model, dataFilePath);
            
            Console.WriteLine($"Generated model class: {modelFilePath}");
            Console.WriteLine($"Generated model data: {dataFilePath}");
        }

        private void GenerateModelClass(MonoGameModel model, string className, string filePath)
        {
            var code = $@"using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace MinecraftModels
{{
    public static class {className}
    {{
        public static List<VertexPositionNormalTexture> GetVertices()
        {{
            var vertices = new List<VertexPositionNormalTexture>();
            
{GenerateVertexData(model)}
            
            return vertices;
        }}

        public static List<int> GetIndices()
        {{
            var indices = new List<int>();
            
{GenerateIndexData(model)}
            
            return indices;
        }}

        public static string[] GetTextureNames()
        {{
            return new string[] {{ {string.Join(", ", model.TexturePaths.Select(t => $"\"{t}\""))} }};
        }}
    }}
}}";

            File.WriteAllText(filePath, code);
        }

        private string GenerateVertexData(MonoGameModel model)
        {
            var vertexCode = "            // Vertices by mesh:\n";
            
            foreach (var mesh in model.Meshes)
            {
                vertexCode += $"            // Mesh: {mesh.Name}\n";
                
                foreach (var vertex in mesh.Vertices)
                {
                    vertexCode += $"            vertices.Add(new VertexPositionNormalTexture(" +
                                 $"new Vector3({vertex.Position.X}f, {vertex.Position.Y}f, {vertex.Position.Z}f), " +
                                 $"new Vector3({vertex.Normal.X}f, {vertex.Normal.Y}f, {vertex.Normal.Z}f), " +
                                 $"new Vector2({vertex.TextureCoordinate.X}f, {vertex.TextureCoordinate.Y}f)));\n";
                }
                vertexCode += "\n";
            }
            
            return vertexCode;
        }

        private string GenerateIndexData(MonoGameModel model)
        {
            var indexCode = "            // Indices by mesh:\n";
            
            foreach (var mesh in model.Meshes)
            {
                indexCode += $"            // Mesh: {mesh.Name}\n";
                indexCode += $"            indices.AddRange(new int[] {{ {string.Join(", ", mesh.Indices)} }});\n\n";
            }
            
            return indexCode;
        }

        private void GenerateModelDataFile(MonoGameModel model, string filePath)
        {
            var json = JsonConvert.SerializeObject(model, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        private string SanitizeClassName(string name)
        {
            // Remove invalid characters and ensure valid C# class name
            var sanitized = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            
            if (string.IsNullOrEmpty(sanitized) || char.IsDigit(sanitized[0]))
            {
                sanitized = "Model" + sanitized;
            }
            
            return sanitized;
        }
    }
}
