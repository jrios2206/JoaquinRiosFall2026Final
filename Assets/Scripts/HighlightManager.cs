using UnityEngine;

public class HighlightManager : MonoBehaviour
{
    public FlockManager flockManager;
    public GameObject highlightPrefabs;
    public GameObject grids;
    public FoxScript[] foxes;
    public GameObject warningPrefab;
    

    GameObject[] _highlights = new GameObject[4];
    Vector2Int[] _directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    GameObject[] _warnings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < _highlights.Length; i++)
        {
            _highlights[i] = Instantiate(highlightPrefabs, grids.transform);
        }
        _warnings = new GameObject[foxes.Length];
        for (int i = 0; i < _warnings.Length; i++)
        {
            _warnings[i] = Instantiate(warningPrefab, grids.transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2Int pos =  flockManager.flock[flockManager.selectedIndex].gridPos;
        for (int i = 0; i < _highlights.Length; i++)
        {
            Vector2Int target = pos + _directions[i]; 
            _highlights[i].transform.position = new  Vector3(target.x, 0.07f,  target.y);
        }

        for (int i = 0; i < foxes.Length; i++)
        {
            foxes[i].NewTarget();
            Vector2Int next = foxes[i].NextStep();
            _warnings[i].transform.position = new  Vector3(next.x, 0.08f, next.y);
        }

    }
}
