using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class VeyrapuramBlockoutBuilder : MonoBehaviour
{
    [Header("City grid")]
    [SerializeField, Min(1)] int blocksX = 5;
    [SerializeField, Min(1)] int blocksZ = 5;
    [SerializeField, Min(28f)] float blockSpacing = 48f;
    [SerializeField, Min(6f)] float roadWidth = 10f;
    [SerializeField] int seed = 2026;
    [Header("District look")]
    [SerializeField] bool createStreetLights = true;
    [SerializeField] bool createRoadMarkings = true;

    readonly Dictionary<int, Material> materials = new Dictionary<int, Material>();
    readonly List<Material> ownedMaterials = new List<Material>();

    [ContextMenu("Build Veyrapuram Greybox")]
    public void Build()
    {
        ClearGenerated();
        Random.State previousRandomState = Random.state;
        Random.InitState(seed);

        float width = blocksX * blockSpacing + roadWidth;
        float depth = blocksZ * blockSpacing + roadWidth;
        CreatePart("City Ground", PrimitiveType.Cube, new Vector3(0f, -0.55f, 0f),
            new Vector3(width + 40f, 1f, depth + 40f), new Color(0.19f, 0.28f, 0.20f));

        float startX = -((blocksX - 1) * blockSpacing) * 0.5f;
        float startZ = -((blocksZ - 1) * blockSpacing) * 0.5f;

        for (int z = 0; z < blocksZ; z++)
        {
            float roadZ = startZ + z * blockSpacing;
            CreatePart("East West Road " + z, PrimitiveType.Cube, new Vector3(0f, -0.035f, roadZ),
                new Vector3(width, 0.12f, roadWidth), new Color(0.12f, 0.13f, 0.14f));
            if (createRoadMarkings) CreateLaneMarks(true, roadZ, width);
        }

        for (int x = 0; x < blocksX; x++)
        {
            float roadX = startX + x * blockSpacing;
            CreatePart("North South Road " + x, PrimitiveType.Cube, new Vector3(roadX, -0.025f, 0f),
                new Vector3(roadWidth, 0.14f, depth), new Color(0.12f, 0.13f, 0.14f));
            if (createRoadMarkings) CreateLaneMarks(false, roadX, depth);
        }

        for (int x = 0; x < blocksX - 1; x++)
        for (int z = 0; z < blocksZ - 1; z++)
        {
            float centerX = startX + (x + 0.5f) * blockSpacing;
            float centerZ = startZ + (z + 0.5f) * blockSpacing;
            CreateBlock(x, z, centerX, centerZ);
        }

        if (createStreetLights) CreateLights(startX, startZ, width, depth);
        Random.state = previousRandomState;
    }

    void CreateBlock(int x, int z, float centerX, float centerZ)
    {
        float plotSize = blockSpacing - roadWidth - 3f;
        CreatePart("Pavement " + x + "-" + z, PrimitiveType.Cube,
            new Vector3(centerX, 0.04f, centerZ), new Vector3(plotSize, 0.18f, plotSize),
            new Color(0.38f, 0.39f, 0.37f));

        int buildingCount = Random.Range(2, 5);
        for (int i = 0; i < buildingCount; i++)
        {
            float sx = Random.Range(7f, 13f);
            float sz = Random.Range(7f, 13f);
            float height = Random.Range(7f, 34f);
            float localX = Random.Range(-plotSize * 0.28f, plotSize * 0.28f);
            float localZ = Random.Range(-plotSize * 0.28f, plotSize * 0.28f);
            Color facade = new Color(Random.Range(0.42f, 0.72f), Random.Range(0.43f, 0.70f),
                Random.Range(0.42f, 0.68f));
            CreatePart("Building " + x + "-" + z + "-" + i, PrimitiveType.Cube,
                new Vector3(centerX + localX, 0.18f + height * 0.5f, centerZ + localZ),
                new Vector3(sx, height, sz), facade);
        }
    }

    void CreateLaneMarks(bool horizontal, float roadCenter, float length)
    {
        int marks = Mathf.FloorToInt(length / 12f);
        for (int i = 0; i < marks; i++)
        {
            float along = -length * 0.5f + 6f + i * 12f;
            Vector3 position = horizontal ? new Vector3(along, 0.04f, roadCenter) : new Vector3(roadCenter, 0.04f, along);
            Vector3 scale = horizontal ? new Vector3(4f, 0.025f, 0.16f) : new Vector3(0.16f, 0.025f, 4f);
            CreatePart("Lane Mark", PrimitiveType.Cube, position, scale, new Color(0.85f, 0.82f, 0.62f), false);
        }
    }

    void CreateLights(float startX, float startZ, float width, float depth)
    {
        for (int x = 0; x < blocksX; x++)
        for (int z = 0; z < blocksZ; z++)
        {
            float px = startX + x * blockSpacing + roadWidth * 0.7f;
            float pz = startZ + z * blockSpacing + roadWidth * 0.7f;
            CreatePart("Street Light Pole", PrimitiveType.Cylinder, new Vector3(px, 2.4f, pz),
                new Vector3(0.12f, 2.4f, 0.12f), new Color(0.12f, 0.13f, 0.14f), false);
            CreatePart("Street Light Head", PrimitiveType.Cube, new Vector3(px + 0.35f, 4.75f, pz),
                new Vector3(0.8f, 0.12f, 0.28f), new Color(0.86f, 0.79f, 0.55f), false);
        }
    }

    void CreatePart(string objectName, PrimitiveType type, Vector3 localPosition, Vector3 scale, Color color, bool keepCollider = true)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.SetParent(transform, false);
        item.transform.localPosition = localPosition;
        item.transform.localScale = scale;
        if (!keepCollider)
        {
            Collider generatedCollider = item.GetComponent<Collider>();
            if (generatedCollider)
            {
                if (Application.isPlaying) Destroy(generatedCollider);
                else DestroyImmediate(generatedCollider);
            }
        }
        int key = color.GetHashCode();
        if (!materials.TryGetValue(key, out Material material))
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                material = new Material(shader) { color = color };
                materials[key] = material;
                ownedMaterials.Add(material);
            }
        }
        if (material) item.GetComponent<Renderer>().sharedMaterial = material;
    }

    void ClearGenerated()
    {
        for (int i = ownedMaterials.Count - 1; i >= 0; i--)
        {
            Material material = ownedMaterials[i];
            if (!material) continue;
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
        ownedMaterials.Clear();
        materials.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
    }
}
