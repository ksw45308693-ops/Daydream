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
    public float attackRange = 1.0f; // [중요] 궁수는 이걸 길게(5.0) 설정
    public float attackPower = 20.0f;
    public float attackCooldown = 1.0f;

    [Header("Ranged Attack (Optional)")]
    public GameObject projectilePrefab; // [추가] 화살 프리팹 (비워두면 전사)
    public Transform firePoint;         // [추가] 화살 나가는 위치 (활 끝)

    [Header("Components")]
    public Slider hpSlider;
    public Animator anim;

    private float lastAttackTime;
    private Transform target;
    public LayerMask targetLayer;

    void Start()
    {
        currentHP = maxHP;
        if (hpSlider != null) { hpSlider.maxValue = maxHP; hpSlider.value = currentHP; }
    }

    void Update()
    {
        DetectEnemy();

        if (target != null)
        {
            if (anim != null) anim.SetInteger("AnimState", 1);
            Attack();
        }
        else
        {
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
        Vector2 rayOrigin = transform.position + Vector3.up * 0.5f;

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

            // [수정된 부분] 화살 프리팹이 있으면 -> 원거리 공격!
            if (projectilePrefab != null)
            {
                FireProjectile();
            }
            // 화살 프리팹이 없으면 -> 기존 근거리 공격!
            else
            {
                MeleeAttack();
            }
        }
    }

    // [신규] 화살 발사 함수
    void FireProjectile()
    {
        // 화살 생성 위치가 없으면 그냥 내 위치에서 생성
        Vector3 spawnPos = (firePoint != null) ? firePoint.position : transform.position;

        GameObject arrowObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        Projectile arrowScript = arrowObj.GetComponent<Projectile>();

        // 화살에게 "저 녀석(target)을 공격해!"라고 명령
        // 적군의 팀 코드 계산 (내가 0이면 적은 1, 내가 1이면 적은 0)
        int enemyTeamCode = (myTeam == Team.Player) ? 1 : 0;

        arrowScript.Setup(target, enemyTeamCode, attackPower);
    }

    // [기존] 근접 공격 함수
    void MeleeAttack()
    {
        UnitController enemyUnit = target.GetComponent<UnitController>();
        if (enemyUnit != null && (int)enemyUnit.myTeam != (int)this.myTeam)
            enemyUnit.TakeDamage(attackPower);

        Tower tower = target.GetComponent<Tower>();
        if (tower != null && (int)tower.myTeam != (int)this.myTeam)
            tower.TakeDamage(attackPower);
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

    public void AttackMonster() { }
}