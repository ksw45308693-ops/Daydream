using UnityEngine;
using UnityEngine.UI;

public class UnitController : MonoBehaviour
{
    public enum Team { Player, Enemy }
    public Team myTeam;

    [Header("Stats")]
    public float maxHP = 100f;
    public float currentHP;
    public float moveSpeed = 2.0f;
    public float attackRange = 1.0f;
    public float attackPower = 20.0f;
    public float attackCooldown = 1.0f;

    [Header("Components")]
    public Slider hpSlider;
    public Animator anim; // [추가] 애니메이터 연결 슬롯

    private float lastAttackTime;
    private Transform target;
    public LayerMask targetLayer;

    void Start()
    {
        currentHP = maxHP;
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }

    void Update()
    {
        DetectEnemy();

        if (target != null)
        {
            // [추가] 적이 있으면 -> 공격 애니메이션 (1번)
            if (anim != null) anim.SetInteger("AnimState", 1);
            Attack();
        }
        else
        {
            // [추가] 적이 없으면 -> 달리기 애니메이션 (2번)
            if (anim != null) anim.SetInteger("AnimState", 2);
            Move();
        }
    }

    void Move()
    {
        Vector3 direction = (myTeam == Team.Player) ? Vector3.right : Vector3.left;
        transform.Translate(direction * moveSpeed * Time.deltaTime);
    }

    void DetectEnemy()
    {
        Vector2 dir = (myTeam == Team.Player) ? Vector2.right : Vector2.left;
        Vector2 rayOrigin = transform.position + Vector3.up * 0.5f; // 무릎 높이 발사

        Debug.DrawRay(rayOrigin, dir * attackRange, Color.red);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, dir, attackRange, targetLayer);

        if (hit.collider != null) target = hit.transform;
        else target = null;
    }

    void Attack()
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            lastAttackTime = Time.time;

            // 데미지 처리 (Unit 또는 Tower)
            UnitController enemyUnit = target.GetComponent<UnitController>();
            if (enemyUnit != null && (int)enemyUnit.myTeam != (int)this.myTeam)
                enemyUnit.TakeDamage(attackPower);

            Tower tower = target.GetComponent<Tower>();
            if (tower != null && (int)tower.myTeam != (int)this.myTeam)
                tower.TakeDamage(attackPower);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (hpSlider != null) hpSlider.value = currentHP;
        if (currentHP <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }

    // [보너스] 혹시 애니메이션 이벤트 오류가 난다면 이 빈 함수를 추가하세요
    public void AttackMonster() { }
}