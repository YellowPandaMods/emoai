using Newtonsoft.Json;
using System.Collections.Generic;

namespace MinecraftModelConverter.Models
{
    public class BlockbenchModel
    {
        [JsonProperty("meta")]
        public BlockbenchMeta Meta { get; set; } = new();

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("geometry_name")]
        public string GeometryName { get; set; } = string.Empty;

        [JsonProperty("model_identifier")]
        public string ModelIdentifier { get; set; } = string.Empty;

        [JsonProperty("visible_box")]
        public List<int> VisibleBox { get; set; } = new();

        [JsonProperty("variable_placeholders")]
        public string VariablePlaceholders { get; set; } = string.Empty;

        [JsonProperty("variable_placeholder_buttons")]
        public List<object> VariablePlaceholderButtons { get; set; } = new();

        [JsonProperty("resolution")]
        public BlockbenchResolution Resolution { get; set; } = new();

        [JsonProperty("elements")]
        public List<BlockbenchElement> Elements { get; set; } = new();

        [JsonProperty("outliner")]
        public List<object> Outliner { get; set; } = new();

        [JsonProperty("textures")]
        public List<BlockbenchTexture> Textures { get; set; } = new();

        [JsonProperty("animations")]
        public List<object> Animations { get; set; } = new();

        [JsonProperty("animation_controllers")]
        public List<object> AnimationControllers { get; set; } = new();
    }

    public class BlockbenchMeta
    {
        [JsonProperty("format_version")]
        public string FormatVersion { get; set; } = string.Empty;

        [JsonProperty("model_format")]
        public string ModelFormat { get; set; } = string.Empty;

        [JsonProperty("box_uv")]
        public bool BoxUv { get; set; }
    }

    public class BlockbenchResolution
    {
        [JsonProperty("width")]
        public int Width { get; set; }

        [JsonProperty("height")]
        public int Height { get; set; }
    }

    public class BlockbenchTexture
    {
        [JsonProperty("path")]
        public string Path { get; set; } = string.Empty;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("folder")]
        public string Folder { get; set; } = string.Empty;

        [JsonProperty("namespace")]
        public string Namespace { get; set; } = string.Empty;

        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("particle")]
        public bool Particle { get; set; }

        [JsonProperty("render_mode")]
        public string RenderMode { get; set; } = string.Empty;

        [JsonProperty("visible")]
        public bool Visible { get; set; }

        [JsonProperty("mode")]
        public string Mode { get; set; } = string.Empty;

        [JsonProperty("saved")]
        public bool Saved { get; set; }

        [JsonProperty("uuid")]
        public string Uuid { get; set; } = string.Empty;

        [JsonProperty("relative_path")]
        public string RelativePath { get; set; } = string.Empty;

        [JsonProperty("source")]
        public string Source { get; set; } = string.Empty;
    }
}
