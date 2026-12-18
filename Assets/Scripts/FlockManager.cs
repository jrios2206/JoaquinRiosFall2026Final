using Unity.Cinemachine;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class FlockManager : MonoBehaviour
{
    public GameObject grid;
    public bool gameOver = false;
    public CinemachineCamera cam;
    public ChickenScript[] flock;
    public int selectedIndex;
    public FoxScript[] foxes;
    public Transform farm;
    public Vector2Int farmGridPosition;
    public int savedCount;
    public int neededTowin;
    public int movesPerTurn;
    public int movesLeft;
    public TMP_Text statusText;
    public TMP_Text endText;
    public AudioSource speaker;
    public AudioClip savedSound;
    public AudioClip deadSound;
    public AudioClip chickenSoundTab;
    public AudioSource chickenSound;
    
    public int eatenCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        farmGridPosition.x = Mathf.RoundToInt(farm.position.x);
        farmGridPosition.y = Mathf.RoundToInt(farm.position.z);
        farm.position = new Vector3(farmGridPosition.x, farm.position.y, farmGridPosition.y);
        neededTowin = Mathf.CeilToInt(flock.Length * 0.8f);
        cam.Follow = flock[selectedIndex].transform;
        movesPerTurn = 2;
        movesLeft = movesPerTurn;

    }

    // Update is called once per frame
    void Update()
    {   
        statusText.text = "Moves: " + movesLeft + "   Saved: " + savedCount + "/" + neededTowin + "   Eaten: " + eatenCount; 
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            flock[selectedIndex].Move(new Vector2Int(0, 1));
            CheckFarm();
            UseMove();

        }

        else if (Input.GetKeyDown(KeyCode.S))
        {
            flock[selectedIndex].Move(new Vector2Int(0, -1));
            CheckFarm();
            UseMove();
        }

        else if (Input.GetKeyDown(KeyCode.A))
        {
            flock[selectedIndex].Move(new Vector2Int(-1, 0));
            CheckFarm();
            UseMove();
        }

        else if (Input.GetKeyDown(KeyCode.D))
        {
            flock[selectedIndex].Move(new Vector2Int(1,0));
            CheckFarm();
            UseMove();

        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            chickenSound.clip = chickenSoundTab;
            chickenSound.Play();
            SelectNext();
        }



    }

    void CheckFarm()
    {
        ChickenScript chicken = flock[selectedIndex];
        if (chicken.gridPos == farmGridPosition)
        {
            savedCount++; // +1 saved
            speaker.PlayOneShot(savedSound);
            chicken.gameObject.SetActive(false); // hide it just like the moles
            SelectNext();
            Debug.Log("Saved: " + savedCount);

            if (savedCount >= neededTowin)
            {
                endText.text = "YOU WIN!\nPress R to restart";
                endText.gameObject.SetActive(true);
                gameOver = true;
                hideEverything();
            }
        }
    }

    void UseMove()
    {
        movesLeft--;
        if (movesLeft <= 0)
        {
            for (int i = 0; i < foxes.Length; i++)
            {
                if (gameOver) // making sure the fox doesnt chase invisible stuff
                {
                    break;
                }
                foxes[i].TakeTurn();
            }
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
        speaker.PlayOneShot(deadSound);
        Debug.Log("Eaten: " + eatenCount);
        SelectNext();
        if (flock.Length - eatenCount < neededTowin)
        {
            endText.text = "THE FOX GOT YOU!\nPress R to restart";
            endText.gameObject.SetActive(true);
            gameOver = true;
            hideEverything();
        }
    }

    void hideEverything()
    {
        for (int i = 0; i < flock.Length; i++)
        {
            flock[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < foxes.Length; i++)
        { 
            foxes[i].gameObject.SetActive(false);
        }
        
        farm.gameObject.SetActive(false);
        grid.gameObject.SetActive(false);
    }
}

