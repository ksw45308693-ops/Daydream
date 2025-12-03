using UnityEngine;
using UnityEngine.UI;

public class UnitButton : MonoBehaviour
{
    [Header("Unit Settings")]
    public GameObject unitPrefab;  // 소환할 유닛 프리팹 (프로젝트 창에서 드래그)
    public int cost = 100;         // 유닛 가격
    public float cooldown = 2.0f;  // 재사용 대기시간 (광클 방지)

    [Header("References")]
    public Transform spawnPoint;   // 유닛이 나타날 위치 (아군 기지 앞)

    private Button myButton;       // 내 버튼 컴포넌트
    private bool isCooldown = false;

    void Start()
    {
        myButton = GetComponent<Button>();
        // 버튼을 누르면 SpawnUnit 함수가 실행되도록 연결
        myButton.onClick.AddListener(SpawnUnit);

        // 스폰 포인트가 연결 안 되어 있으면 자동으로 찾기 (PlayerBase 태그 찾기)
        if (spawnPoint == null)
        {
            GameObject baseObj = GameObject.FindGameObjectWithTag("PlayerBase");
            if (baseObj != null) spawnPoint = baseObj.transform;
        }
    }

    void Update()
    {
        // 돈이 부족하거나 쿨타임 중이면 버튼을 흐리게(비활성화) 만듦
        if (GameManager.Instance.currentMoney < cost || isCooldown)
        {
            myButton.interactable = false; // 클릭 불가
        }
        else
        {
            myButton.interactable = true; // 클릭 가능
        }
    }

    void SpawnUnit()
    {
        // GameManager에게 돈 지불 시도
        if (GameManager.Instance.TrySpendMoney(cost))
        {
            // 1. 유닛 생성 (Instantiate)
            // 위치: 스폰 포인트, 회전: 기본값(Identity)
            Instantiate(unitPrefab, spawnPoint.position, Quaternion.identity);

            // 2. 쿨타임 시작
            StartCoroutine(CooldownRoutine());
        }
    }

    // 쿨타임 처리 (코루틴)
    System.Collections.IEnumerator CooldownRoutine()
    {
        isCooldown = true;
        yield return new WaitForSeconds(cooldown);
        isCooldown = false;
    }
}