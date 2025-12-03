using UnityEngine;
using UnityEngine.UI;

public class Tower : MonoBehaviour
{
    public enum Team { Player, Enemy }
    public Team myTeam;

    public float maxHP = 1000;
    public float currentHP;

    public Slider hpSlider;

    void Start()
    {
        currentHP = maxHP;
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (hpSlider != null) hpSlider.value = currentHP;

        if (currentHP <= 0)
        {
            DestroyBase();
        }
    }

    void DestroyBase()
    {
        // [수정] 바로 삭제하지 않고 게임 오버 호출

        // 내 팀이 Enemy라면 -> 플레이어가 이긴 것 (true)
        // 내 팀이 Player라면 -> 플레이어가 진 것 (false)
        bool isPlayerWin = (myTeam == Team.Enemy);

        GameManager.Instance.GameOver(isPlayerWin);

        // 기지는 안 보이게 끄기
        gameObject.SetActive(false);
    }
}