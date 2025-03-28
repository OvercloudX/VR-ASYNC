using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Reference to the rockets for the end game fireworks
    public GameObject rockets;

    // Lists of trophies for players
    public List<GameObject> trophees1;
    public List<GameObject> trophees2;

    // Player and related objects
    public GameObject player;
    public GameObject body;

    // Spawn points for various game elements
    public Transform playerSpawnPoint;
    public Transform roomSpawnPoint;
    public Transform spawnPointIsland1;
    public Transform spawnPointIsland2;
    public Transform cannon1SpawnPoint;
    public Transform cannon2SpawnPoint;
    public Transform FloatingSpawnPoint;

    // UI element for displaying text
    public GameObject textMeshPro;

    // Reference to the blocks in the game
    public GameObject blocks;

    // Current turn number
    private int turn = 0;

    // Duration of each turn in seconds
    private int turnsDuration = 30;

    // Reference to a script for displaying temporary text
    public DisplayTemporaryText tempText;

    // References to cannons and bullets
    public GameObject cannon1;
    public GameObject cannon2;
    public GameObject bullet1;
    public GameObject bullet2;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize the game with Player 1's turn
        textMeshPro.GetComponent<TMPro.TextMeshPro>().text = "Player 1";
        player.GetComponent<respawn>().respawnPoint = roomSpawnPoint;
        player.GetComponent<respawn>().respawnPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        // Currently unused
    }

    // Starts a new turn
    public void startTurn()
    {
        turn++;

        // If it's not the first turn, play a fast replay
        if (turn > 1)
        {
            StartCoroutine(PlayingFastReplay());
        }
        else
        {
            StartCoroutine(PlayingTurn());
        }
    }

    // Coroutine for playing a fast replay of the previous turn
    IEnumerator PlayingFastReplay()
    {
        // Move player to the floating spawn point
        player.GetComponent<respawn>().respawnPoint = FloatingSpawnPoint;
        player.GetComponent<respawn>().respawnPlayer();

        // Show recording text
        tempText.showRecording();

        // Start replaying movements for all game objects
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

        // Wait until all objects stop replaying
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

        allStopped = false;
        while (!allStopped)
        {
            allStopped = true;
            if (cannon1.GetComponent<CubeMove2>().isReplaying)
            {
                allStopped = false;
            }
            if (bullet1.GetComponent<CubeMove2>().isReplaying)
            {
                allStopped = false;
            }
            if (cannon2.GetComponent<CubeMove2>().isReplaying)
            {
                allStopped = false;
            }
            if (bullet2.GetComponent<CubeMove2>().isReplaying)
            {
                allStopped = false;
            }
            yield return null;
        }

        // Stop replaying movements for all game objects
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

        // Hide recording text
        tempText.hideRecording();

        // Start the next turn
        StartCoroutine(PlayingTurn());
    }

    // Coroutine for playing a turn
    IEnumerator PlayingTurn()
    {
        // Respawn the player on their respective island
        if (turn % 2 != 0)
        {
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland1;
        }
        else
        {
            player.GetComponent<respawn>().respawnPoint = spawnPointIsland2;
        }
        player.GetComponent<respawn>().respawnPlayer();

        // Start recording movements for all game objects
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

        // Display appropriate message based on the turn number
        if (turn <= 2)
        {
            tempText.DisplayTextForSeconds("Protect your objects !", 10);
        }
        else
        {
            tempText.DisplayTextForSeconds("GO !", 5);
        }

        // Wait for the turn duration
        yield return new WaitForSeconds(turnsDuration);

        // Move the player to the cannon
        if (turn % 2 != 0)
        {
            player.GetComponent<respawn>().respawnPoint = cannon1SpawnPoint;
        }
        else
        {
            player.GetComponent<respawn>().respawnPoint = cannon2SpawnPoint;
        }
        player.GetComponent<respawn>().respawnPlayer();

        // Start the cannon phase
        StartCoroutine(PlayingCannon());
    }

    // Coroutine for the cannon phase
    IEnumerator PlayingCannon()
    {
        // Display appropriate message based on the turn number
        if (turn <= 2)
        {
            tempText.DisplayTextForSeconds("Destroy the ennemie's objects !", 10);
        }
        else
        {
            tempText.DisplayTextForSeconds("DESTRUCTION !", 5);
        }

        // Wait for the turn duration
        yield return new WaitForSeconds(turnsDuration);

        // Stop recording movements for all game objects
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

        // Check if either player has won
        if (player1Win() || player2Win())
        {
            StartCoroutine(endGame());
        }
        else
        {
            // Move the player back to the room and update the turn text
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

    // Coroutine for ending the game
    public IEnumerator endGame()
    {
        // Fire the fireworks
        foreach (Transform child in rockets.transform)
        {
            // Activate the rocket
            child.gameObject.SetActive(true);
            // Wait for a random time between 0.1 and 0.5 seconds
            yield return new WaitForSeconds(Random.Range(.1f, .5f));
        }

        // Display the winner
        if (player1Win())
        {
            tempText.DisplayTextForSeconds("Player 1 wins !", 10);
        }
        else
        {
            tempText.DisplayTextForSeconds("Player 2 wins !", 10);
        }
    }

    // Check if Player 1 has won
    private bool player1Win()
    {
        foreach (GameObject trophee in trophees1)
        {
            if (!trophee.GetComponent<getDestroyed>().isDestroyed)
            {
                return false;
            }
        }
        return true;
    }

    // Check if Player 2 has won
    private bool player2Win()
    {
        foreach (GameObject trophee in trophees2)
        {
            if (!trophee.GetComponent<getDestroyed>().isDestroyed)
            {
                return false;
            }
        }
        return true;
    }
}
