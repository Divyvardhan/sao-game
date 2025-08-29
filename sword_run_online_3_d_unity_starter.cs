using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float laneDistance = 3.0f; // distance between lanes
    public float jumpForce = 7f;
    public float slideDuration = 1f;

    private CharacterController controller;
    private Animator anim;
    private int lane = 1; // 0 = left, 1 = middle, 2 = right
    private float gravity = -20f;
    private Vector3 velocity;
    private bool isSliding = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (!GameManager.instance.isGameStarted)
            return;

        // Forward movement
        Vector3 move = Vector3.forward * forwardSpeed * Time.deltaTime;

        // Lane switching
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (lane > 0) lane--;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (lane < 2) lane++;
        }

        Vector3 targetPosition = transform.position.z * Vector3.forward;
        if (lane == 0) targetPosition += Vector3.left * laneDistance;
        else if (lane == 2) targetPosition += Vector3.right * laneDistance;

        transform.position = Vector3.Lerp(transform.position, new Vector3(targetPosition.x, transform.position.y, targetPosition.z), 10 * Time.deltaTime);

        // Jump
        if (controller.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                velocity.y = jumpForce;
                anim.SetTrigger("Jump");
            }
        }

        // Slide
        if (Input.GetKeyDown(KeyCode.DownArrow) && !isSliding)
        {
            StartCoroutine(Slide());
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move((move + velocity * Time.deltaTime));
    }

    IEnumerator Slide()
    {
        isSliding = true;
        anim.SetTrigger("Slide");
        controller.height = 1f; // reduce height for sliding
        yield return new WaitForSeconds(slideDuration);
        controller.height = 2f; // reset
        isSliding = false;
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool isGameStarted = false;
    public Text scoreText;
    private float score;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (!isGameStarted)
        {
            if (Input.anyKeyDown)
            {
                isGameStarted = true;
            }
        }
        else
        {
            score += Time.deltaTime * 10;
            scoreText.text = "Score: " + ((int)score).ToString();
        }
    }
}

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs;
    private Transform playerTransform;
    private float spawnZ = 0.0f;
    private float tileLength = 30.0f;
    private int tilesOnScreen = 7;
    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        for (int i = 0; i < tilesOnScreen; i++)
        {
            if (i < 2)
                SpawnTile(0);
            else
                SpawnTile(Random.Range(0, tilePrefabs.Length));
        }
    }

    void Update()
    {
        if (playerTransform.position.z - 35 > (spawnZ - tilesOnScreen * tileLength))
        {
            SpawnTile(Random.Range(0, tilePrefabs.Length));
            DeleteTile();
        }
    }

    void SpawnTile(int tileIndex)
    {
        GameObject go = Instantiate(tilePrefabs[tileIndex], Vector3.forward * spawnZ, Quaternion.identity);
        activeTiles.Add(go);
        spawnZ += tileLength;
    }

    void DeleteTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}
