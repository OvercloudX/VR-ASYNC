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
    public GameObject body;
    // spawn point
    public Transform playerSpawnPoint;
    public Transform roomSpawnPoint;
    public Transform spawnPointIsland1;
    public Transform spawnPointIsland2;
    public Transform cannon1SpawnPoint;
    public Transform cannon2SpawnPoint;
    public Transform FloatingSpawnPoint;

    public GameObject textMeshPro;

    public GameObject blocks;

    private int turn=0;

    private int turnsDuration = 30;

    public DisplayTemporaryText tempText;
    public GameObject cannon1;
    public GameObject cannon2;
    public GameObject bullet1;
    public GameObject bullet2;



    // Start is called before the first frame update
    void Start()
    {
        textMeshPro.GetComponent<TMPro.TextMeshPro>().text = "Player 1";
        player.GetComponent<respawn>().respawnPoint = roomSpawnPoint;
        player.GetComponent<respawn>().respawnPlayer();

        // start the game
        // turn = 5;
        // startTurn();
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
        cannon1.GetComponent<CubeMove2>().StartReplaying();
        bullet1.GetComponent<CubeMove2>().StartReplaying();
        cannon2.GetComponent<CubeMove2>().StartReplaying();
        bullet2.GetComponent<CubeMove2>().StartReplaying();
        foreach (Transform child in body.transform)
        {
            child.GetComponent<follow>().isActive = false;
            child.GetComponent<Renderer>().enabled = true;
            child.GetComponent<CubeMove2>().StartReplaying();
        }
        foreach (GameObject trophee in trophees1)
        {
            trophee.GetComponent<CubeMove2>().StartReplaying();
        }
        foreach (GameObject trophee in trophees2)
        {
            trophee.GetComponent<CubeMove2>().StartReplaying();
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
        cannon1.GetComponent<CubeMove2>().StopReplaying();
        bullet1.GetComponent<CubeMove2>().StopReplaying();
        cannon2.GetComponent<CubeMove2>().StopReplaying();
        bullet2.GetComponent<CubeMove2>().StopReplaying();
        foreach (Transform child in body.transform)
        {
            child.GetComponent<CubeMove2>().StopReplaying();
            child.GetComponent<follow>().isActive = true;
            child.GetComponent<Renderer>().enabled = false;
        }
        foreach (GameObject trophee in trophees1)
        {
            trophee.GetComponent<CubeMove2>().StopReplaying();
        }
        foreach (GameObject trophee in trophees2)
        {
            trophee.GetComponent<CubeMove2>().StopReplaying();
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
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland1;
        }
        else
        {
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland2;
        }
        player.GetComponent<respawn>().respawnPlayer();

        // start recording for all the blocks
        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StartRecording();
        }
        cannon1.GetComponent<CubeMove2>().StartRecording();
        bullet1.GetComponent<CubeMove2>().StartRecording();
        cannon2.GetComponent<CubeMove2>().StartRecording();
        bullet2.GetComponent<CubeMove2>().StartRecording();
        foreach (Transform child in body.transform)
        {
            child.GetComponent<follow>().isActive = true;
            child.GetComponent<Renderer>().enabled = false;
            child.GetComponent<CubeMove2>().StartRecording();
        }
        foreach (GameObject trophee in trophees1)
        {
            trophee.GetComponent<CubeMove2>().StartRecording();
        }
        foreach (GameObject trophee in trophees2)
        {
            trophee.GetComponent<CubeMove2>().StartRecording();
        }

        if (turn <= 2){
            tempText.DisplayTextForSeconds("Protect your objects !", 10);
        } else {
            tempText.DisplayTextForSeconds("GO !", 5);
        }

        // let it play for x seconds
        yield return new WaitForSeconds(turnsDuration);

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
        if (turn <= 2){
            tempText.DisplayTextForSeconds("Destroy the ennemie's objects !", 10);
        } else {
            tempText.DisplayTextForSeconds("DESTRUCTION !", 5);
        }

        yield return new WaitForSeconds(turnsDuration);

        // stop recording

        foreach (Transform child in blocks.transform)
        {
            child.GetComponent<CubeMove2>().StopRecording();
        }

        cannon1.GetComponent<CubeMove2>().StopRecording();
        bullet1.GetComponent<CubeMove2>().StopRecording();
        cannon2.GetComponent<CubeMove2>().StopRecording();
        bullet2.GetComponent<CubeMove2>().StopRecording();

        foreach (Transform child in body.transform)
        {
            child.GetComponent<CubeMove2>().StopRecording();
            child.GetComponent<follow>().isActive = false;
        }

        foreach (GameObject trophee in trophees1)
        {
            trophee.GetComponent<CubeMove2>().StopRecording();
        }
        foreach (GameObject trophee in trophees2)
        {
            trophee.GetComponent<CubeMove2>().StopRecording();
        }


        if(player1Win() || player2Win()) { // if win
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

        // print the winner.
        if (player1Win())
        {
            tempText.DisplayTextForSeconds("Player 1 wins !", 10);
        }
        else
        {
            tempText.DisplayTextForSeconds("Player 2 wins !", 10);
        }
    }

    private bool player1Win()
    {
        foreach(GameObject trophee in trophees1)
        {
            if (!trophee.GetComponent<getDestroyed>().isDestroyed)
            {
                return false;
            }
        }
        return true;
    }

    private bool player2Win()
    {
        foreach(GameObject trophee in trophees2)
        {
            if (!trophee.GetComponent<getDestroyed>().isDestroyed)
            {
                return false;
            }
        }
        return true;
    }
}
