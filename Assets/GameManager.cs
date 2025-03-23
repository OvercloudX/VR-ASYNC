using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject rockets;

    // list of trophees for players
    public List<GameObject> trophees1;
    public List<GameObject> trophees2;

    // player
    public GameObject player;
    // spawn point
    public Transform playerSpawnPoint;
    public Transform roomSpawnPoint;
    public Transform spawnPointIsland1;
    public Transform spawnPointIsland2;
    public Transform cannon1SpawnPoint;
    public Transform cannon2SpawnPoint;
    public Transform FloatingSpawnPoint;
    public Transform cannon1;
    public Transform cannon2;
    public GameObject cannon;
    private GameObject cannonObj;

    public GameObject textMeshPro;

    public GameObject blocks;

    private int turn=0;

    private int turnsDuration = 15;

    public DisplayTemporaryText tempText;

    // Start is called before the first frame update
    void Start()
    {
        textMeshPro.GetComponent<TMPro.TextMeshPro>().text = "Player 1";
        player.GetComponent<respawn>().respawnPoint = roomSpawnPoint;
        player.GetComponent<respawn>().respawnPlayer();

        // start the game
        //startTurn();

        //tempText.DisplayTextForSeconds("Protect your objects !", 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startTurn()
    {
        turn++;

        // replay the scene if it can happen
        if (turn > 1)
        {
            StartCoroutine(PlayingFastReplay());
        } else {
            StartCoroutine(PlayingTurn());
        }
    }

    IEnumerator PlayingFastReplay()
    {
        // move player
        player.GetComponent<respawn>().respawnPoint = FloatingSpawnPoint;
        player.GetComponent<respawn>().respawnPlayer();

        tempText.showRecording();

        // start replay of the blocks
        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StartReplaying();
        }

        // wait for all the CubeMove2.isReplaying to be false
        bool allStopped = false;
        while (!allStopped)
        {
            allStopped = true;
            foreach (Transform child in blocks.transform)
            {
                if (child.GetComponent<CubeMove2>().isReplaying)
                {
                    allStopped = false;
                    break;
                }
            }
            yield return null;
        }

        // stop replay of the blocks
        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StopReplaying();
        }

        tempText.hideRecording();

        // start a countdown of the turn
        StartCoroutine(PlayingTurn());
    }

    IEnumerator PlayingTurn()
    {
        // respawn the player in his island
        if (turn % 2 != 0)
        {
            cannonObj = Instantiate(cannon, cannon1.position, cannon1.rotation);
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland1;
        }
        else
        {
            cannonObj = Instantiate(cannon, cannon2.position, cannon2.rotation);
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland2;
        }
        player.GetComponent<respawn>().respawnPlayer();

        // start recording for all the blocks
        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StartRecording();
        }

        if (turn <= 2){
            tempText.DisplayTextForSeconds("Protect your objects !", 4);
        } else {
            tempText.DisplayTextForSeconds("GO !", 2);
        }

        // let it play for x seconds
        yield return new WaitForSeconds(turnsDuration);

        // stop recording for all the blocks
        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StopRecording();
        }

        // move the player to the cannon
        if (turn % 2 != 0)
        {
            player.GetComponent<respawn>().respawnPoint = cannon1SpawnPoint;
        }
        else
        {
            player.GetComponent<respawn>().respawnPoint = cannon2SpawnPoint;
        }
        player.GetComponent<respawn>().respawnPlayer();

        // start the cannon coroutine
        StartCoroutine(PlayingCannon());
    }

    IEnumerator PlayingCannon()
    {
        // start recording for the cannon

        // start replay for the cannon


        if (turn <= 2){
            tempText.DisplayTextForSeconds("Destroy the ennemie's objects !", 4);
        } else {
            tempText.DisplayTextForSeconds("DESTRUCTION !", 2);
        }

        yield return new WaitForSeconds(turnsDuration);
        if (cannonObj != null)
        {
            DestroyImmediate(cannonObj);
        }

        // let it play for x seconds
        yield return new WaitForSeconds(2);//turnsDuration);


        if(false){ // if win
            StartCoroutine(endGame());
        }
        else{
            // move the player to the room
            if (turn % 2 != 1)
            {
                textMeshPro.GetComponent<TMPro.TextMeshPro>().text = "Player 1";
            }
            else
            {
                textMeshPro.GetComponent<TMPro.TextMeshPro>().text = "Player 2";
            }
            player.GetComponent<respawn>().respawnPoint = roomSpawnPoint;
            player.GetComponent<respawn>().respawnPlayer();
        }
    }

    public IEnumerator endGame()
    {
        // check if player 1 or player 2 won
        // display the winner

        // fire the fireworks
        foreach (Transform child in rockets.transform)
        {
            // activate the rocket
            child.gameObject.SetActive(true);
            // wait random time between .1 and .5 seconds
            yield return new WaitForSeconds(Random.Range(.1f, .5f));
        }
    }
}
