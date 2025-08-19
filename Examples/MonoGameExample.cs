using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace MinecraftModelConverter.Examples
{
    /// <summary>
    /// Example showing how to use converted Minecraft models in MonoGame
    /// </summary>
    public class MinecraftModelRenderer
    {
        private GraphicsDevice graphicsDevice;
        private VertexBuffer? vertexBuffer;
        private IndexBuffer? indexBuffer;
        private Texture2D[]? textures;
        private BasicEffect effect;
        private List<VertexPositionNormalTexture>? vertices;
        private List<int>? indices;

        public MinecraftModelRenderer(GraphicsDevice graphicsDevice)
        {
            this.graphicsDevice = graphicsDevice;
            
            // Create a basic effect for rendering
            effect = new BasicEffect(graphicsDevice)
            {
                VertexColorEnabled = false,
                TextureEnabled = true,
                LightingEnabled = true
            };

            // Set up default lighting
            effect.EnableDefaultLighting();
            effect.PreferPerPixelLighting = true;
        }

        /// <summary>
        /// Load a converted model using the generated static class
        /// </summary>
        /// <typeparam name="T">Generated model class (e.g., Creeper)</typeparam>
        public void LoadModel<T>() where T : class
        {
            // Use reflection to call the static methods of the generated model class
            var getVerticesMethod = typeof(T).GetMethod("GetVertices");
            var getIndicesMethod = typeof(T).GetMethod("GetIndices");
            var getTextureNamesMethod = typeof(T).GetMethod("GetTextureNames");

            if (getVerticesMethod != null && getIndicesMethod != null)
            {
                vertices = (List<VertexPositionNormalTexture>)getVerticesMethod.Invoke(null, null)!;
                indices = (List<int>)getIndicesMethod.Invoke(null, null)!;

                CreateBuffers();
            }

            if (getTextureNamesMethod != null)
            {
                var textureNames = (string[])getTextureNamesMethod.Invoke(null, null)!;
                // Note: You'll need to load textures using your content manager
                // LoadTextures(textureNames);
            }
        }

        /// <summary>
        /// Alternative method to load model from data (if you prefer runtime loading)
        /// </summary>
        public void LoadModelFromData(List<VertexPositionNormalTexture> vertices, List<int> indices, Texture2D[] textures)
        {
            this.vertices = vertices;
            this.indices = indices;
            this.textures = textures;
            
            CreateBuffers();
        }

        private void CreateBuffers()
        {
            if (vertices?.Count > 0)
            {
                vertexBuffer = new VertexBuffer(graphicsDevice, typeof(VertexPositionNormalTexture), 
                    vertices.Count, BufferUsage.WriteOnly);
                vertexBuffer.SetData(vertices.ToArray());
            }

            if (indices?.Count > 0)
            {
                indexBuffer = new IndexBuffer(graphicsDevice, typeof(int), 
                    indices.Count, BufferUsage.WriteOnly);
                indexBuffer.SetData(indices.ToArray());
            }
        }

        public void Draw(Matrix world, Matrix view, Matrix projection, int textureIndex = 0)
        {
            if (vertexBuffer == null || indexBuffer == null)
                return;

            // Set up the effect
            effect.World = world;
            effect.View = view;
            effect.Projection = projection;

            if (textures != null && textureIndex < textures.Length)
            {
                effect.Texture = textures[textureIndex];
            }

            // Set vertex buffer and index buffer
            graphicsDevice.SetVertexBuffer(vertexBuffer);
            graphicsDevice.Indices = indexBuffer;

            // Draw the model
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    0, 0, indices?.Count / 3 ?? 0);
            }
        }

        public void Dispose()
        {
            vertexBuffer?.Dispose();
            indexBuffer?.Dispose();
            effect?.Dispose();
        }
    }

    /// <summary>
    /// Example Game class showing integration
    /// </summary>
    public class MinecraftModelGame : Game
    {
        private GraphicsDeviceManager graphics;
        private MinecraftModelRenderer? modelRenderer;
        
        // Camera matrices
        private Matrix worldMatrix;
        private Matrix viewMatrix;
        private Matrix projectionMatrix;

        public MinecraftModelGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        protected override void LoadContent()
        {
            modelRenderer = new MinecraftModelRenderer(GraphicsDevice);
            
            // Example: Load a converted model
            // modelRenderer.LoadModel<GeneratedCreeperModel>();
            
            // Set up camera
            viewMatrix = Matrix.CreateLookAt(
                new Vector3(0, 0, 3), // Camera position
                new Vector3(0, 0, 0), // Look at point
                Vector3.Up);          // Up vector

            projectionMatrix = Matrix.CreatePerspectiveFieldOfView(
                MathHelper.ToRadians(45f),
                GraphicsDevice.Viewport.AspectRatio,
                0.1f, 100f);

            worldMatrix = Matrix.Identity;
        }

        protected override void Update(GameTime gameTime)
        {
            // Rotate the model
            worldMatrix = Matrix.CreateRotationY((float)gameTime.TotalGameTime.TotalSeconds);
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // Enable depth testing
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;

            // Draw the model
            modelRenderer?.Draw(worldMatrix, viewMatrix, projectionMatrix);

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            modelRenderer?.Dispose();
            base.UnloadContent();
        }
    }
}
