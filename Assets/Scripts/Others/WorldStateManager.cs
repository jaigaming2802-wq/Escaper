
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class WorldStateManager : MonoBehaviour
{
    public static WorldStateManager Instance { get; private set; }

    private Rigidbody[] worldObjects;

    private Vector3[] savedPositions;
    private Quaternion[] savedRotations;
    private Vector3[] savedVelocities;
    private Vector3[] savedAngularVelocities;

    private bool[] savedKinematicStates;
    private bool[] savedGravityStates;

    private NavMeshAgent[] enemies;

    private Vector3[] enemyStartingPositions;
    private Quaternion[] enemyStartingRotations;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        FindWorldObjects();
    }

    private void FindWorldObjects()
    {
        // Find all Rigidbody objects
        Rigidbody[] allRigidbodies =
            FindObjectsByType<Rigidbody>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        List<Rigidbody> objects = new List<Rigidbody>();

        foreach (Rigidbody rb in allRigidbodies)
        {
            if (rb != null && !rb.CompareTag("Player"))
            {
                objects.Add(rb);
            }
        }

        worldObjects = objects.ToArray();

        savedPositions = new Vector3[worldObjects.Length];
        savedRotations = new Quaternion[worldObjects.Length];
        savedVelocities = new Vector3[worldObjects.Length];
        savedAngularVelocities = new Vector3[worldObjects.Length];

        savedKinematicStates = new bool[worldObjects.Length];
        savedGravityStates = new bool[worldObjects.Length];

        // Find all Enemy NavMeshAgents
        enemies =
            FindObjectsByType<NavMeshAgent>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        enemyStartingPositions = new Vector3[enemies.Length];
        enemyStartingRotations = new Quaternion[enemies.Length];

        // Save original enemy positions permanently
        for (int i = 0; i < enemies.Length; i++)
        {
            enemyStartingPositions[i] = enemies[i].transform.position;
            enemyStartingRotations[i] = enemies[i].transform.rotation;
        }

        Debug.Log(
            "World Objects Found: " + worldObjects.Length +
            " | Enemies Found: " + enemies.Length
        );
    }

    // Save environment state at each checkpoint
    public void SaveWorldState()
    {
        for (int i = 0; i < worldObjects.Length; i++)
        {
            Rigidbody rb = worldObjects[i];

            if (rb == null)
                continue;

            savedPositions[i] = rb.position;
            savedRotations[i] = rb.rotation;

            savedVelocities[i] = rb.linearVelocity;
            savedAngularVelocities[i] = rb.angularVelocity;

            savedKinematicStates[i] = rb.isKinematic;
            savedGravityStates[i] = rb.useGravity;
        }

        Debug.Log("World State Saved!");
    }

    // Restore environment and return enemy to original position
    public void RestoreWorldState()
    {
        // Restore movable objects to last checkpoint state
        for (int i = 0; i < worldObjects.Length; i++)
        {
            Rigidbody rb = worldObjects[i];

            if (rb == null)
                continue;

            rb.isKinematic = true;

            rb.position = savedPositions[i];
            rb.rotation = savedRotations[i];

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.useGravity = savedGravityStates[i];
        }

        Physics.SyncTransforms();

        for (int i = 0; i < worldObjects.Length; i++)
        {
            Rigidbody rb = worldObjects[i];

            if (rb == null)
                continue;

            rb.isKinematic = savedKinematicStates[i];

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Return every enemy to its original starting position
        for (int i = 0; i < enemies.Length; i++)
        {
            NavMeshAgent agent = enemies[i];

            if (agent == null)
                continue;

            agent.isStopped = true;
            agent.ResetPath();

            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.Warp(enemyStartingPositions[i]);
            }
            else
            {
                agent.transform.position = enemyStartingPositions[i];
            }

            agent.transform.rotation = enemyStartingRotations[i];

            if (agent.enabled)
            {
                agent.velocity = Vector3.zero;
                agent.isStopped = false;
            }
        }

        Physics.SyncTransforms();

        Debug.Log("World State Restored! Enemy returned to starting position.");
    }
}
