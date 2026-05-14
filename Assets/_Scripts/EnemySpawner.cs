using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn")]
    [SerializeField] private SpawnSlot[] spawnSlots;

    [Header("Wait Area")]
    [SerializeField] private WaitSlot[] waitSlots;

    [Header("Exit")]
    [SerializeField] private Transform[] exitPoints;

    [Header("Settings")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float overlapRadius = 0.5f;

    private float waitTime;
    private Queue<WaitSlot> freeWaitSlots = new Queue<WaitSlot>();

    private void Start()
    {
        waitTime = spawnInterval;
        foreach (WaitSlot slot in waitSlots)
        {
            freeWaitSlots.Enqueue(slot);
        }
    }

    private void Update()
    {
        waitTime += Time.deltaTime;

        if(waitTime >= spawnInterval)
        {
            Spawn();
            waitTime = 0f;
        }
    }

    private void Spawn()
    {
        if (freeWaitSlots.Count <= 0) return;

        SpawnSlot freeSpawn = GetFreeSpawnSlot();

        if (freeSpawn == null) return;

        WaitSlot reservedWaitSlot = freeWaitSlots.Dequeue();
        reservedWaitSlot.reserved = true;

        GameObject enemyObj = Instantiate(enemyPrefab, freeSpawn.transform.position, freeSpawn.transform.rotation);

        freeSpawn.occupied = true;
        Transform exit = exitPoints[Random.Range(0, exitPoints.Length)];

        Enemy1 enemy = enemyObj.GetComponent<Enemy1>();
        if(enemy != null)
        {
            enemy.Setup(freeSpawn, reservedWaitSlot, exit, this);
        }
    }

    private SpawnSlot GetFreeSpawnSlot()
    {
        foreach (SpawnSlot slot in spawnSlots)
        {
            if (slot.occupied) continue;

            bool checkOverlap = Physics2D.OverlapCircle(slot.transform.position, overlapRadius, enemyLayer);

            if (!checkOverlap)
            {
                return slot;
            }
        }

        return null;
    }

    public void ReleaseWaitSlot(WaitSlot slot)
    {
        slot.reserved = false;
        slot.owner = null;

        freeWaitSlots.Enqueue(slot);
    }
}