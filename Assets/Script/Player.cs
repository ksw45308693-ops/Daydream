using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public string playerName;
    public int currentHP;
    public int maxHP;
    public int attackPower;
    public int gold = 0;
    public int upgradeCost = 50;

    public float attackRange = 1.5f;
    public float moveSpeed = 3.0f; // [추가] 이동 속도

    public Animator anim;
    public Text nameText;
    public Text hpText;
    public Text goldText;
    public Text upgradeText;

    public GameObject monster;

    void Start()
    {
        nameText.text = playerName;
        monster = GameObject.FindGameObjectWithTag("Monster");
        UpdateUpgradeUI();
    }

    void Update()
    {
        hpText.text = currentHP + " / " + maxHP;
        if (goldText != null) goldText.text = "Gold: " + gold + " G";

        // 몬스터가 존재할 때
        if (monster != null)
        {
            float distance = Vector2.Distance(transform.position, monster.transform.position);

            // 1. 몬스터가 살아있고
            if (monster.GetComponent<Monster>().currentHP > 0)
            {
                // 2. 거리가 멀면 -> 달려간다 (Run)
                if (distance > attackRange)
                {
                    // 몬스터 쪽으로 이동
                    transform.position = Vector2.MoveTowards(transform.position, monster.transform.position, moveSpeed * Time.deltaTime);
                    anim.SetInteger("AnimState", 2); // 달리기 애니메이션 (2번)
                }
                // 3. 거리가 가까우면 -> 공격한다 (Attack)
                else
                {
                    anim.SetInteger("AnimState", 1); // 공격 애니메이션 (1번)
                }
            }
            else // 몬스터가 죽었으면
            {
                anim.SetInteger("AnimState", 0); // 대기
                monster = null;
            }
        }
        else // 몬스터가 없으면
        {
            anim.SetInteger("AnimState", 0); // 대기
        }
    }

    public void AttackMonster()
    {
        if (monster != null)
        {
            float distance = Vector2.Distance(transform.position, monster.transform.position);
            if (distance <= attackRange)
            {
                monster.GetComponent<Monster>().currentHP -= attackPower;
            }
        }
    }

    public void UpgradeAttack()
    {
        if (gold >= upgradeCost)
        {
            gold -= upgradeCost;
            attackPower += 2;
            upgradeCost += 50;
            UpdateUpgradeUI();
        }
    }

    void UpdateUpgradeUI()
    {
        if (upgradeText != null)
            upgradeText.text = "공격력 UP\n(" + upgradeCost + " G)";
    }
}