#!/bin/bash

# Batch conversion script for Minecraft models
# Usage: ./batch_convert.sh input_directory output_directory

if [ $# -ne 2 ]; then
    echo "Usage: $0 <input_directory> <output_directory>"
    echo "  input_directory - Directory containing .bbmodel or .json files"
    echo "  output_directory - Directory to save converted MonoGame models"
    exit 1
fi

INPUT_DIR="$1"
OUTPUT_DIR="$2"

if [ ! -d "$INPUT_DIR" ]; then
    echo "Error: Input directory '$INPUT_DIR' does not exist."
    exit 1
fi

# Create output directory if it doesn't exist
mkdir -p "$OUTPUT_DIR"

# Find all .bbmodel and .json files
echo "Searching for model files in '$INPUT_DIR'..."
find "$INPUT_DIR" -type f \( -name "*.bbmodel" -o -name "*.json" \) | while read -r file; do
    echo "Converting: $file"
    
    # Get the filename without extension for organizing output
    filename=$(basename "$file")
    name_no_ext="${filename%.*}"
    
    # Create subdirectory for each model
    model_output_dir="$OUTPUT_DIR/$name_no_ext"
    mkdir -p "$model_output_dir"
    
    # Convert the model
    dotnet run -- "$file" "$model_output_dir"
    
    if [ $? -eq 0 ]; then
        echo "  ✓ Successfully converted '$filename'"
    else
        echo "  ✗ Failed to convert '$filename'"
    fi
    echo
done

echo "Batch conversion completed!"
echo "Output saved to: $OUTPUT_DIR"
