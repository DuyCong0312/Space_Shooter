using UnityEngine;
using System.Collections;

public class Enemy1 : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitTime = 2f;

    private SpawnSlot spawnSlot;
    private WaitSlot waitSlot;
    private Transform exitPoint;

    private EnemySpawner spawner;

    public void Setup(SpawnSlot assignedSpawn, WaitSlot assignedWait, Transform assignedExit, EnemySpawner assignedSpawner)
    {
        spawnSlot = assignedSpawn;
        waitSlot = assignedWait;
        exitPoint = assignedExit;
        waitSlot.owner = this;
        spawner = assignedSpawner;

        StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        yield return MoveTo(waitSlot.transform.position);
        spawnSlot.occupied = false;

        yield return new WaitForSeconds(waitTime);

        yield return MoveTo(exitPoint.position);
        spawner.ReleaseWaitSlot(waitSlot);
        Destroy(gameObject);
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        while (Vector2.Distance(transform.position, target) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }
}