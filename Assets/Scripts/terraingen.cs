using UnityEngine;

public class terraingen : MonoBehaviour
{
    public int width = 500;
    public int height = 500;

    public int resolution = 1025;  

    public float scale = 20f;
    public float offsetX = 100f;
    public float offsetY = 100f;

    public float radius = 200f;     
    public float dropDepth = 500f;  
    public float hillHeight = 20f;  
    
    
    public TerrainLayer topLayer;    // grass on the circle
    public TerrainLayer cliffLayer;  // rock on the edge
    public TerrainLayer floorLayer;  // dirt on the outside floor

    public float cliffWidth = 15f;   
    public float cliffBlend = 5f;   


    private void Start()
    {
        Terrain terrain = GetComponent<Terrain>();
        TerrainCollider col = GetComponent<TerrainCollider>();

        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, -dropDepth, p.z);

        terrain.terrainData = GenerateTerrain(terrain.terrainData);

        if (col != null)
        {
            col.terrainData = null;
            col.terrainData = terrain.terrainData;
        }

        Physics.SyncTransforms();
    }

    TerrainData GenerateTerrain(TerrainData terrainData)
    {
        float totalHeight = dropDepth + hillHeight;

        terrainData.heightmapResolution = resolution;
        terrainData.size = new Vector3(width, totalHeight, height);
        terrainData.SetHeights(0, 0, GenerateHeights(totalHeight));
        PaintMaterials(terrainData);
        return terrainData;
    }

    float[,] GenerateHeights(float totalHeight)
    {
        float[,] heights = new float[resolution, resolution];
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float u = (float)x / (resolution - 1);
                float v = (float)y / (resolution - 1);

                float dx = (u - 0.5f) * width;
                float dy = (v - 0.5f) * height;
                bool inside = Mathf.Sqrt(dx * dx + dy * dy) <= radius;

                if (!inside)
                {
                    heights[y, x] = 0f; // the floor = -dropDepth in world space
                    continue;
                }

                float noise = Mathf.PerlinNoise(u * scale + offsetX, v * scale + offsetY);
                heights[y, x] = (dropDepth + noise * hillHeight) / totalHeight;
            }
        }
        return heights;
    }
    
   
    void PaintMaterials(TerrainData td)
    {
        td.terrainLayers = new TerrainLayer[] { topLayer, cliffLayer, floorLayer };

        int res = td.alphamapResolution;
        float[,,] maps = new float[res, res, 3];

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / (res - 1);
                float v = (float)y / (res - 1);

                float dx = (u - 0.5f) * width;
                float dy = (v - 0.5f) * height;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                // 1 near the edge (either side of it), fading to 0 away from it
                float edge = 1f - Mathf.InverseLerp(cliffWidth, cliffWidth + cliffBlend, Mathf.Abs(dist - radius));

                float cliff = edge;
                float rest = 1f - cliff;
                bool inside = dist <= radius;

                maps[y, x, 0] = inside ? rest : 0f;   // top
                maps[y, x, 1] = cliff;                // cliff
                maps[y, x, 2] = inside ? 0f : rest;   // floor
            }
        }

        td.SetAlphamaps(0, 0, maps);
    }
}


