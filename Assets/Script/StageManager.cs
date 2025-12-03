using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageManager : MonoBehaviour
{
    public Text stageText; // 화면 상단 스테이지 표시 텍스트
    public int stage = 1;  // 현재 스테이지 (초기값 1)

    void Start()
    {
        UpdateStage(); // 게임 시작 시 텍스트 갱신
    }

    // 스테이지 텍스트 갱신 함수
    public void UpdateStage()
    {
        stageText.text = "STAGE " + stage;
    }
}