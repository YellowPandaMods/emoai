using Newtonsoft.Json;
using System.Collections.Generic;

namespace MinecraftModelConverter.Models
{
    public class BlockbenchElement
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("box_uv")]
        public bool BoxUv { get; set; }

        [JsonProperty("rescale")]
        public bool Rescale { get; set; }

        [JsonProperty("locked")]
        public bool Locked { get; set; }

        [JsonProperty("from")]
        public List<float> From { get; set; } = new();

        [JsonProperty("to")]
        public List<float> To { get; set; } = new();

        [JsonProperty("autouv")]
        public int AutoUv { get; set; }

        [JsonProperty("color")]
        public int Color { get; set; }

        [JsonProperty("origin")]
        public List<float> Origin { get; set; } = new();

        [JsonProperty("rotation")]
        public List<float> Rotation { get; set; } = new();

        [JsonProperty("faces")]
        public BlockbenchFaces Faces { get; set; } = new();

        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty;

        [JsonProperty("uuid")]
        public string Uuid { get; set; } = string.Empty;
    }

    public class BlockbenchFaces
    {
        [JsonProperty("north")]
        public BlockbenchFace? North { get; set; }

        [JsonProperty("east")]
        public BlockbenchFace? East { get; set; }

        [JsonProperty("south")]
        public BlockbenchFace? South { get; set; }

        [JsonProperty("west")]
        public BlockbenchFace? West { get; set; }

        [JsonProperty("up")]
        public BlockbenchFace? Up { get; set; }

        [JsonProperty("down")]
        public BlockbenchFace? Down { get; set; }
    }

    public class BlockbenchFace
    {
        [JsonProperty("uv")]
        public List<float> Uv { get; set; } = new();

        [JsonProperty("texture")]
        public int Texture { get; set; }
    }
}
