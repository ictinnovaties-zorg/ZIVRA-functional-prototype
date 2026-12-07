using Oculus.Interaction.Grab.GrabSurfaces;
using UnityEngine;

public class BalloonSpawner : MonoBehaviour
{
    public GameObject balloonPrefab;
    public Transform playerCamera;
    private GameObject currentBalloon;
    private Vector3 startingPosition;
    public bool initialised = false;
    private float timer = 0f;

    void Start()
    {
        
        
        
    }

    void Update()
    {

        if (!initialised)
        {
            timer += Time.deltaTime;
        }
        if (timer>=5f)
        {
            initialised = true;
            startingPosition = playerCamera.position;
            Debug.Log("starting " + startingPosition);
            timer = 0f;
        }
        //  Respawns only if the current balloon has been popped
        if (currentBalloon == null && initialised)
        {
            SpawnBalloon();
        }
    }

    public void SpawnBalloon()
    {
        // Calculates a random position before the player

        float x = Random.Range(-1.0f,1.0f);
        float y = Random.Range(-0.5f, 0.5f);
        Vector3 spawnPos = startingPosition + new Vector3(x,y,1) * 0.45f;

      
        //spawnPos.y += Random.Range(0.0f, 0.5f); // small vertical variation

        //  Creates one balloon at the time
        currentBalloon = Instantiate(balloonPrefab, spawnPos, Quaternion.identity);
    }
}
