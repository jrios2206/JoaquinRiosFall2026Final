using UnityEngine;

public class GridManager : MonoBehaviour
{
    public GameObject tilePrefab;

    public int width = 10;
    public int height = 10;
    public float tileSize = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = new Vector3((x - width / 2) * tileSize, 0, (y - height / 2) * tileSize);
                Instantiate(tilePrefab, position, Quaternion.identity, transform);
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
