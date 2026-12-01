using Unity.Cinemachine;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public bool gameOver = false;
    public CinemachineCamera cam;
    public ChickenScript[] flock;
    public int selectedIndex;
    public FoxScript fox;
    public Transform farm;
    public int savedCount;
    public int neededTowin;
    public int movesPerTurn;
    public int movesLeft;

    public int eatenCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        neededTowin = Mathf.CeilToInt(flock.Length * 0.8f);
        cam.Follow = flock[selectedIndex].transform;
        movesPerTurn = 2;
        movesLeft = movesPerTurn;

    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            flock[selectedIndex].Move(new Vector3(0, 0, 1));
            CheckFarm();
            UseMove();

        }

        else if (Input.GetKeyDown(KeyCode.S))
        {
            flock[selectedIndex].Move(new Vector3(0, 0, -1));
            CheckFarm();
            UseMove();
        }

        else if (Input.GetKeyDown(KeyCode.A))
        {
            flock[selectedIndex].Move(new Vector3(-1, 0, 0));
            CheckFarm();
            UseMove();
        }

        else if (Input.GetKeyDown(KeyCode.D))
        {
            flock[selectedIndex].Move(new Vector3(1, 0, 0));
            CheckFarm();
            UseMove();

        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SelectNext();
        }



    }

    void CheckFarm()
    {
        ChickenScript chicken = flock[selectedIndex];
        if (Mathf.Approximately(chicken.transform.position.x, farm.position.x) &&
            Mathf.Approximately(chicken.transform.position.z, farm.position.z))
        {
            savedCount++; // +1 saved
            chicken.gameObject.SetActive(false); // hide it just like the moles
            SelectNext();
            Debug.Log("Saved: " + savedCount);

            if (savedCount >= neededTowin)
            {
                Debug.Log("YOU WIN");
                gameOver = true;
            }
        }
    }

    void UseMove()
    {
        movesLeft--;

        if (movesLeft <= 0)
        {
            fox.TakeTurn();
            movesLeft = movesPerTurn;
        }
    }

    void SelectNext()
    {
        for (int i = 0; i < flock.Length; i++)
        {
            selectedIndex++;
            if (selectedIndex >= flock.Length)
            {
                selectedIndex = 0;
            }

            if (flock[selectedIndex].gameObject.activeSelf)
            {
                break;
            }
        }

        cam.Follow = flock[selectedIndex].transform;
    }

    public void ChickensEaten()
    {
        eatenCount++;
        Debug.unityLogger.Log("Eaten: " + eatenCount);
        SelectNext();
        if (flock.Length - eatenCount < neededTowin)
        {

            Debug.Log("You LOSE");
            gameOver = true;
        }
    }
}

