using UnityEngine;

public class VeyrapuramBlockoutBuilder : MonoBehaviour
{
    [SerializeField] int blocksX = 5;
    [SerializeField] int blocksZ = 5;
    [SerializeField] float blockSpacing = 35f;

    [ContextMenu("Build Veyrapuram Greybox")]
    public void Build()
    {
        for (int x = 0; x < blocksX; x++)
        for (int z = 0; z < blocksZ; z++)
        {
            float px = (x - (blocksX - 1) * 0.5f) * blockSpacing;
            float pz = (z - (blocksZ - 1) * 0.5f) * blockSpacing;
            CreatePrimitive("Road Block " + x + "-" + z, PrimitiveType.Cube,
                new Vector3(px, -0.15f, pz), new Vector3(28f, 0.3f, 28f), new Color(0.22f,0.23f,0.24f));
            if ((x + z) % 3 != 0)
                CreatePrimitive("Building " + x + "-" + z, PrimitiveType.Cube,
                    new Vector3(px + 7f, 3f, pz + 6f), new Vector3(9f, 6f + ((x*z)%4)*2f, 9f),
                    new Color(0.55f,0.58f,0.6f));
        }
    }

    void CreatePrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.SetParent(transform);
        item.transform.position = position;
        item.transform.localScale = scale;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null)
        {
            var material = new Material(shader);
            material.color = color;
            item.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
