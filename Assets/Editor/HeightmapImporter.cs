using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor script to import a heightmap texture (TIFF/PNG) to terrain
/// Usage: Select a Terrain in the Hierarchy, then use menu Tools > Import Heightmap to Terrain
/// </summary>
public class HeightmapImporter : EditorWindow
{
    [MenuItem("Tools/Import Heightmap to Terrain")]
    static void ImportHeightmap()
    {
        // Get selected terrain
        Terrain terrain = Selection.activeGameObject?.GetComponent<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Error", "Please select a Terrain in the Hierarchy first.", "OK");
            return;
        }

        // Open file dialog
        string path = EditorUtility.OpenFilePanel("Select Heightmap", "Assets/TerrainSampleAssets/Textures/Heightmaps", "tiff,tif,png");
        if (string.IsNullOrEmpty(path))
            return;

        // Convert to relative path
        if (path.StartsWith(Application.dataPath))
        {
            path = "Assets" + path.Substring(Application.dataPath.Length);
        }

        // Load heightmap texture
        Texture2D heightmap = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (heightmap == null)
        {
            EditorUtility.DisplayDialog("Error", "Failed to load heightmap. Make sure the texture import settings allow reading.", "OK");
            return;
        }

        // Check if texture is readable
        if (!heightmap.isReadable)
        {
            EditorUtility.DisplayDialog("Texture Not Readable", 
                "Please enable 'Read/Write' in the texture import settings:\n" +
                "1. Select the heightmap texture\n" +
                "2. In Inspector, enable 'Read/Write'\n" +
                "3. Click Apply\n" +
                "4. Try again", "OK");
            return;
        }

        ApplyHeightmap(terrain, heightmap);
        EditorUtility.DisplayDialog("Success", "Heightmap applied to terrain!", "OK");
    }

    static void ApplyHeightmap(Terrain terrain, Texture2D heightmap)
    {
        TerrainData terrainData = terrain.terrainData;
        int resolution = terrainData.heightmapResolution;

        // Resize terrain heightmap resolution if needed
        if (heightmap.width != resolution - 1)
        {
            // Use the heightmap's resolution (Unity heightmap is size+1)
            resolution = Mathf.ClosestPowerOfTwo(heightmap.width) + 1;
            terrainData.heightmapResolution = resolution;
        }

        float[,] heights = new float[resolution, resolution];
        Color[] pixels = heightmap.GetPixels();

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Sample from the source heightmap
                int srcX = Mathf.Clamp(x * heightmap.width / resolution, 0, heightmap.width - 1);
                int srcY = Mathf.Clamp(y * heightmap.height / resolution, 0, heightmap.height - 1);
                
                Color pixel = pixels[srcY * heightmap.width + srcX];
                // Use grayscale value as height (0-1 range)
                heights[y, x] = pixel.grayscale;
            }
        }

        terrainData.SetHeights(0, 0, heights);
        Debug.Log($"Heightmap applied: {heightmap.width}x{heightmap.height} -> Terrain resolution {resolution}");
    }
}
