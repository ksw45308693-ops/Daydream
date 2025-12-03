using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;  // 소환할 적 유닛 프리팹
    public float spawnInterval = 3.0f; // 몇 초마다 나올지 (3초)
    public Transform spawnPoint;    // 적이 나타날 위치 (적 기지 앞)

    [Header("Game State")]
    public bool isSpawning = true;  // 게임 끝나면 끄기 위해

    void Start()
    {
        // 게임 시작하면 바로 생산 라인 가동!
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        // 무한 반복 (게임이 진행되는 동안)
        while (isSpawning)
        {
            yield return new WaitForSeconds(spawnInterval); // 3초 대기

            // 유닛 생성!
            if (enemyPrefab != null && spawnPoint != null)
            {
                Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            }
        }
    }

    // 게임 오버 시 생산 중단용 함수
    public void StopSpawning()
    {
        isSpawning = false;
    }
}