using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace MinecraftModelConverter.Models
{
    public class MonoGameModel
    {
        public string Name { get; set; } = string.Empty;
        public List<MonoGameMesh> Meshes { get; set; } = new();
        public List<string> TexturePaths { get; set; } = new();
    }

    public class MonoGameMesh
    {
        public string Name { get; set; } = string.Empty;
        public List<VertexPositionNormalTexture> Vertices { get; set; } = new();
        public List<int> Indices { get; set; } = new();
        public int TextureIndex { get; set; } = 0;
    }

    public static class MonoGameModelExtensions
    {
        public static void AddCube(this MonoGameMesh mesh, Vector3 from, Vector3 to, BlockbenchFaces faces, int baseVertexIndex)
        {
            var vertices = new List<VertexPositionNormalTexture>();
            var indices = new List<int>();

            // Define the 8 corners of the cube
            var corners = new Vector3[]
            {
                new Vector3(from.X, from.Y, from.Z), // 0: min x, min y, min z
                new Vector3(to.X, from.Y, from.Z),   // 1: max x, min y, min z
                new Vector3(to.X, to.Y, from.Z),     // 2: max x, max y, min z
                new Vector3(from.X, to.Y, from.Z),   // 3: min x, max y, min z
                new Vector3(from.X, from.Y, to.Z),   // 4: min x, min y, max z
                new Vector3(to.X, from.Y, to.Z),     // 5: max x, min y, max z
                new Vector3(to.X, to.Y, to.Z),       // 6: max x, max y, max z
                new Vector3(from.X, to.Y, to.Z)      // 7: min x, max y, max z
            };

            int currentVertexCount = baseVertexIndex;

            // Front face (Z+) - South
            if (faces.South != null)
            {
                AddQuad(vertices, indices, 
                    corners[4], corners[5], corners[6], corners[7], // Front face vertices
                    Vector3.Forward, 
                    faces.South, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            // Back face (Z-) - North
            if (faces.North != null)
            {
                AddQuad(vertices, indices, 
                    corners[1], corners[0], corners[3], corners[2], // Back face vertices (reversed winding)
                    Vector3.Backward, 
                    faces.North, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            // Right face (X+) - East
            if (faces.East != null)
            {
                AddQuad(vertices, indices, 
                    corners[5], corners[1], corners[2], corners[6], // Right face vertices
                    Vector3.Right, 
                    faces.East, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            // Left face (X-) - West
            if (faces.West != null)
            {
                AddQuad(vertices, indices, 
                    corners[0], corners[4], corners[7], corners[3], // Left face vertices
                    Vector3.Left, 
                    faces.West, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            // Top face (Y+) - Up
            if (faces.Up != null)
            {
                AddQuad(vertices, indices, 
                    corners[3], corners[7], corners[6], corners[2], // Top face vertices
                    Vector3.Up, 
                    faces.Up, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            // Bottom face (Y-) - Down
            if (faces.Down != null)
            {
                AddQuad(vertices, indices, 
                    corners[0], corners[1], corners[5], corners[4], // Bottom face vertices
                    Vector3.Down, 
                    faces.Down, 
                    currentVertexCount);
                currentVertexCount += 4;
            }

            mesh.Vertices.AddRange(vertices);
            mesh.Indices.AddRange(indices);
        }

        private static void AddQuad(List<VertexPositionNormalTexture> vertices, List<int> indices, 
            Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, Vector3 normal, BlockbenchFace face, int startIndex)
        {
            // Convert UV coordinates from Blockbench format (0-texture_size) to normalized (0-1)
            // Assuming 16x16 texture size for now - this should be configurable
            float uvScale = 1.0f / 16.0f;
            
            var uv0 = new Vector2(face.Uv[0] * uvScale, face.Uv[1] * uvScale);
            var uv1 = new Vector2(face.Uv[2] * uvScale, face.Uv[1] * uvScale);
            var uv2 = new Vector2(face.Uv[2] * uvScale, face.Uv[3] * uvScale);
            var uv3 = new Vector2(face.Uv[0] * uvScale, face.Uv[3] * uvScale);

            // Add vertices
            vertices.Add(new VertexPositionNormalTexture(v0, normal, uv0));
            vertices.Add(new VertexPositionNormalTexture(v1, normal, uv1));
            vertices.Add(new VertexPositionNormalTexture(v2, normal, uv2));
            vertices.Add(new VertexPositionNormalTexture(v3, normal, uv3));

            // Add indices for two triangles (quad)
            indices.AddRange(new int[] 
            { 
                startIndex + 0, startIndex + 1, startIndex + 2,
                startIndex + 0, startIndex + 2, startIndex + 3
            });
        }
    }
}
