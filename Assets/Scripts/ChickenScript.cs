using UnityEngine;

public class ChickenScript : MonoBehaviour
{
    public float tileSize = 1f;
    public Vector2Int gridPos;
    

    void Start()
    {
        gridPos.x = Mathf.RoundToInt(transform.position.x / tileSize); //  reading where the chicken is standing and turning in into a whole number in the grid
        gridPos.y = Mathf.RoundToInt(transform.position.z / tileSize); // ^ 
        UpdateVisual();
    }

    void UpdateVisual()
    {
        transform.position = new Vector3(gridPos.x * tileSize, transform.position.y, gridPos.y * tileSize);
        
    }
    
    public void Move(Vector2Int direction)
    {
        
        gridPos += direction;
        transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.y));
        UpdateVisual();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
}
