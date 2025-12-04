using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 5.0f;      // 화살 속도
    public float damage = 10.0f;    // 화살 데미지

    private Transform target;       // 추적할 목표
    private int targetTeamCode;     // 적군 팀 코드 (아군:0, 적군:1)

    // 유닛(궁수)이 화살을 쏠 때 호출해서 목표를 알려주는 함수
    public void Setup(Transform newTarget, int enemyTeamCode, float newDamage)
    {
        target = newTarget;
        targetTeamCode = enemyTeamCode;
        damage = newDamage;

        // 화살이 3초 동안 아무것도 못 맞추면 스스로 삭제 (메모리 정리)
        Destroy(gameObject, 3.0f);
    }

    void Update()
    {
        // 목표가 있으면 목표를 향해 날아감
        if (target != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // 목표에 거의 닿았으면 데미지 주고 삭제
            if (Vector2.Distance(transform.position, target.position) < 0.1f)
            {
                HitTarget(target);
            }
        }
        else
        {
            // 목표가 죽어서 사라졌다면? -> 그냥 앞으로 쭉 날아감
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
    }

    void HitTarget(Transform hitTarget)
    {
        // 1. 유닛 타격
        UnitController unit = hitTarget.GetComponent<UnitController>();
        if (unit != null)
        {
            // 팀 확인 후 데미지
            if ((int)unit.myTeam == targetTeamCode)
            {
                unit.TakeDamage(damage);
            }
        }

        // 2. 기지 타격
        Tower tower = hitTarget.GetComponent<Tower>();
        if (tower != null)
        {
            if ((int)tower.myTeam == targetTeamCode)
            {
                tower.TakeDamage(damage);
            }
        }

        // 할 일 다 했으니 화살 삭제
        Destroy(gameObject);
    }
}