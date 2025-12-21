using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace MinecraftModels
{
    public static class simple_cube
    {
        public static List<VertexPositionNormalTexture> GetVertices()
        {
            var vertices = new List<VertexPositionNormalTexture>();
            
            // Vertices by mesh:
            // Mesh: Mesh_Texture_0
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.625f), new Vector3(0f, 0f, -1f), new Vector2(0.75f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.625f), new Vector3(0f, 0f, -1f), new Vector2(1f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.625f), new Vector3(0f, 0f, -1f), new Vector2(1f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.625f), new Vector3(0f, 0f, -1f), new Vector2(0.75f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.375f), new Vector3(0f, 0f, 1f), new Vector2(0.25f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.375f), new Vector3(0f, 0f, 1f), new Vector2(0.5f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.375f), new Vector3(0f, 0f, 1f), new Vector2(0.5f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.375f), new Vector3(0f, 0f, 1f), new Vector2(0.25f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.625f), new Vector3(1f, 0f, 0f), new Vector2(0f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.375f), new Vector3(1f, 0f, 0f), new Vector2(0.25f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.375f), new Vector3(1f, 0f, 0f), new Vector2(0.25f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.625f), new Vector3(1f, 0f, 0f), new Vector2(0f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.375f), new Vector3(-1f, 0f, 0f), new Vector2(0.5f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.625f), new Vector3(-1f, 0f, 0f), new Vector2(0.75f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.625f), new Vector3(-1f, 0f, 0f), new Vector2(0.75f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.375f), new Vector3(-1f, 0f, 0f), new Vector2(0.5f, 0.5f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.375f), new Vector3(0f, 1f, 0f), new Vector2(0.25f, 0f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0.25f, 0.625f), new Vector3(0f, 1f, 0f), new Vector2(0.5f, 0f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.625f), new Vector3(0f, 1f, 0f), new Vector2(0.5f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0.25f, 0.375f), new Vector3(0f, 1f, 0f), new Vector2(0.25f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.375f), new Vector3(0f, -1f, 0f), new Vector2(0.5f, 0f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.375f), new Vector3(0f, -1f, 0f), new Vector2(0.75f, 0f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.625f, 0f, 0.625f), new Vector3(0f, -1f, 0f), new Vector2(0.75f, 0.25f)));
            vertices.Add(new VertexPositionNormalTexture(new Vector3(0.375f, 0f, 0.625f), new Vector3(0f, -1f, 0f), new Vector2(0.5f, 0.25f)));


            
            return vertices;
        }

        public static List<int> GetIndices()
        {
            var indices = new List<int>();
            
            // Indices by mesh:
            // Mesh: Mesh_Texture_0
            indices.AddRange(new int[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7, 8, 9, 10, 8, 10, 11, 12, 13, 14, 12, 14, 15, 16, 17, 18, 16, 18, 19, 20, 21, 22, 20, 22, 23 });


            
            return indices;
        }

        public static string[] GetTextureNames()
        {
            return new string[] { "../textures/texture.png" };
        }
    }
}