using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
 // yeah idk what im doing hopefully tree spaawner works by using tutrioals JAJAJAJAJA
    public GameObject[] treePrefabs; 
    public int treeCount = 40;
    public int boardHalf = 30; 
    public int spawnArea = 45; 
    public int seed = 7; 

    void Start()
    {
        Random.InitState(seed);

        int placed = 0;
        while (placed < treeCount)
        {
            float x = Random.Range(-spawnArea, spawnArea);
            float z = Random.Range(-spawnArea, spawnArea);
            
            if (x > -boardHalf - 2 && x < boardHalf + 1 && z > -boardHalf - 2 && z < boardHalf + 1)
            {
                continue;
            }

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)]; 
            GameObject tree = Instantiate(prefab, new Vector3(x, 0, z), Quaternion.Euler(0, Random.Range(0, 360), 0), transform);

            float size = Random.Range(2.5f, 3.5f);
            tree.transform.localScale = new Vector3(size, size, size);

            placed++;
        }
    }
}   
