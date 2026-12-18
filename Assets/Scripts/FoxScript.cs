using UnityEngine;

public class FoxScript : MonoBehaviour
{
    public float tileSize = 1f;
    public int visionRange = 4;
    public int chaseRange = 7;
    public ChickenScript[] chickens;
    public FlockManager flockManager;
    public Vector2Int gridPos;

    ChickenScript target; // remembered between turns

    void Start()
    {
        gridPos.x = Mathf.RoundToInt(transform.position.x /
                                     tileSize); // reading where the fox is standing and turning it into a grid square
        gridPos.y = Mathf.RoundToInt(transform.position.z / tileSize);
        UpdateVisual();
    }

    void UpdateVisual()
    {
        transform.position = new Vector3(gridPos.x * tileSize, transform.position.y, gridPos.y * tileSize);
    }

    int GridDistance(ChickenScript chicken)
    {
        return Mathf.Abs(gridPos.x - chicken.gridPos.x) + Mathf.Abs(gridPos.y - chicken.gridPos.y);
    }

    public void TakeTurn()
    {
        NewTarget();
        if (target == null)
        {
            return;
        }

        Vector2Int oldPos = gridPos;

        gridPos = NextStep();
        
        Vector2Int direction = gridPos - oldPos;
        if (direction != Vector2Int.zero)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.y));
        }

        UpdateVisual();

        if (gridPos == target.gridPos)
        {
            target.gameObject.SetActive(false);
            flockManager.ChickensEaten();
            target = null;
        }
    }

    public void NewTarget()
    {
        if (target != null)
        {
            if (!target.gameObject.activeSelf || GridDistance(target) > chaseRange)
            {
                target = null;
            }
        }

        if (target == null)
        {
            int closestDistance = int.MaxValue;
            for (int i = 0; i < chickens.Length; i++)
            {
                if (!chickens[i].gameObject.activeSelf) continue;
                int distance = GridDistance(chickens[i]);
                if (distance > visionRange)
                {
                    continue;
                }

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    target = chickens[i];
                }
            }
        }
    }

    public Vector2Int NextStep()
    {
        if (target == null)
        {
            return gridPos;
        }

        if (gridPos.x < target.gridPos.x)
        {
            return gridPos + Vector2Int.right;
        }
        else if (gridPos.x > target.gridPos.x)
        {
            return gridPos + Vector2Int.left;
        }
        else if (gridPos.y < target.gridPos.y)
        {
            return gridPos + Vector2Int.up;
        }
        else if (gridPos.y > target.gridPos.y)
        {
            return gridPos + Vector2Int.down;
        }

        return gridPos;
    }
}