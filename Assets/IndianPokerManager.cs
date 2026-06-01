using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class IndianPokerManager : MonoBehaviour
{
    // --- 게임 상태 관리 ---
    public enum GameState { Init, Betting, Resolve, GameOver }
    public GameState currentState;

    // --- 데이터 변수 ---
    private int playerCard;
    private int enemyCard;
    private int playerChips = 30;
    private int enemyChips = 30;
    private int currentPot = 0; // 판돈

    // --- UI 연결 ---
    [Header("UI References")]
    public TextMeshProUGUI enemyCardTxt;
    public TextMeshProUGUI playerCardTxt;
    public TextMeshProUGUI logTxt;
    public TextMeshProUGUI chipsTxt;

    void Start()
    {
        currentChipsUpdate();
        SetState(GameState.Init);
    }

    public void SetState(GameState nextState)
    {
        currentState = nextState;
        switch (currentState)
        {
            case GameState.Init:
                StartNewRound();
                break;
            case GameState.Betting:
                ProcessAIBehavior();
                break;
            case GameState.Resolve:
                DetermineWinner();
                break;
            case GameState.GameOver:
                logTxt.text = "게임 종료! 누군가 파산했습니다.";
                break;
        }
    }

    // 1. 라운드 시작 및 카드 드로우
    void StartNewRound()
    {
        playerCard = Random.Range(1, 11); // 1 ~ 10 무작위
        enemyCard = Random.Range(1, 11);

        // 기본 판돈 설정
        playerChips--;
        enemyChips--;
        currentPot = 2;

        // UI 업데이트 (내 카드는 숨김)
        enemyCardTxt.text = $"적의 카드: {enemyCard}";
        playerCardTxt.text = "내 카드: ?";
        currentChipsUpdate();

        SetState(GameState.Betting);
    }

    // 2. 임시 AI 행동 (정직한 로봇 타입)
    void ProcessAIBehavior()
    {
        // AI는 플레이어의 카드(playerCard)를 알고 있습니다.
        if (playerCard >= 7)
        {
            logTxt.text = "안드로이드: '당신의 카드는 높군요. 하지만 레이즈하겠습니다.' (+2 칩)";
            enemyChips -= 2;
            currentPot += 2;
        }
        else
        {
            logTxt.text = "안드로이드: '무난한 판이군요. 체크하겠습니다.'";
        }
        currentChipsUpdate();
    }

    // 3. 플레이어의 선택 (UI Button에 연결할 함수들)
    public void OnClickRaise()
    {
        if (currentState != GameState.Betting) return;

        playerChips -= 2;
        currentPot += 2;
        SetState(GameState.Resolve);
    }

    public void OnClickFold()
    {
        if (currentState != GameState.Betting) return;

        logTxt.text = "당신이 포기했습니다! 적이 판돈을 가져갑니다.";
        enemyChips += currentPot;
        currentPot = 0;
        NextRoundOrOver();
    }

    // 4. 승패 판정
    void DetermineWinner()
    {
        playerCardTxt.text = $"내 카드: {playerCard}"; // 내 카드 공개

        if (playerCard > enemyCard)
        {
            logTxt.text = $"승리! 내 패({playerCard})가 적({enemyCard})보다 높습니다! (+{currentPot} 칩)";
            playerChips += currentPot;
        }
        else if (playerCard < enemyCard)
        {
            logTxt.text = $"패배! 내 패({playerCard})가 적({enemyCard})보다 낮습니다.";
            enemyChips += currentPot;
        }
        else
        {
            logTxt.text = "무승부! 판돈을 절반씩 나눕니다.";
            playerChips += currentPot / 2;
            enemyChips += currentPot / 2;
        }

        currentPot = 0;
        NextRoundOrOver();
    }

    void NextRoundOrOver()
    {
        currentChipsUpdate();
        if (playerChips <= 0 || enemyChips <= 0)
        {
            SetState(GameState.GameOver);
        }
        else
        {
            // 3초 뒤 다음 라운드 시작 리액션 대신 우선은 수동 진행 가능하게 하거나 코루틴 연결
            Invoke("ToInitState", 3.0f);
        }
    }

    void ToInitState() { SetState(GameState.Init); }

    void currentChipsUpdate()
    {
        chipsTxt.text = $"나: {playerChips}🪙 | 적: {enemyChips}🪙 \n현재 판돈: {currentPot}🪙";
    }
}