using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Monster : MonoBehaviour
{
    public string monsterName;
    public int currentHP;
    public int maxHP;
    public int attackPower;
    public int dropGold = 10;

    public float moveSpeed = 2.0f; // [추가] 몬스터 이동 속도 (플레이어보다 약간 느리게)
    public float attackRange = 1.5f; // [추가] 몬스터의 공격 사거리

    // [중요] 몬스터가 처음 태어날(부활할) 위치
    public Vector3 spawnPosition = new Vector3(8.0f, -3.0f, 0);

    public Animator anim;
    public Text nameText;
    public Text hpText;
    public GameObject player;
    public StageManager stageManager;

    void Start()
    {
        nameText.text = monsterName;
        currentHP = maxHP;
        player = GameObject.FindGameObjectWithTag("Player");

        // 시작 위치로 이동
        transform.position = spawnPosition;
    }

    void Update()
    {
        hpText.text = currentHP + " / " + maxHP;

        if (currentHP <= 0)
        {
            anim.SetInteger("AnimState", 1); // 죽음 상태 (기존 코드 유지)
            // 죽으면 이동하지 않음
        }
        else
        {
            // 살아있다면 플레이어에게 이동
            if (player != null)
            {
                float distance = Vector2.Distance(transform.position, player.transform.position);

                // 사거리보다 멀면 이동
                if (distance > attackRange)
                {
                    transform.position = Vector2.MoveTowards(transform.position, player.transform.position, moveSpeed * Time.deltaTime);
                    // 몬스터 걷는 애니메이션이 있다면 여기에 추가 (anim.SetInteger...)
                    // 없으면 그냥 미끄러지듯 이동합니다.
                }
            }
        }
    }

    public void Death()
    {
        nameText.gameObject.SetActive(false);
        hpText.gameObject.SetActive(false);
        stageManager.stage++;
        stageManager.UpdateStage();
        if (player != null) player.GetComponent<Player>().gold += dropGold;
    }

    public void OffObject()
    {
        gameObject.SetActive(false);
        Invoke("Revive", 2f);
    }

    void Revive()
    {
        // [핵심] 부활할 때 위치를 오른쪽 끝으로 초기화
        transform.position = spawnPosition;

        gameObject.SetActive(true);
        maxHP += 10;
        currentHP = maxHP;

        nameText.gameObject.SetActive(true);
        hpText.gameObject.SetActive(true);
        anim.SetInteger("AnimState", 0);

        if (player != null)
        {
            player.GetComponent<Player>().monster = this.gameObject;
        }
    }
}