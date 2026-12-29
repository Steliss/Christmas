using System;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(150)]
[AddComponentMenu("LMH/Mini Game Ribbon")]
public sealed class MiniGameRibbon : MonoBehaviour
{
    [Serializable]
    public sealed class Entry
    {
        public string id, title, guideText, keyText;
        public bool useCustom = true;
        public Entry(string id, string title, string guide, string key)
        {
            this.id = id;
            this.title = title;
            guideText = guide;
            keyText = key;
        }
    }

    [SerializeField] CGameFlowManager flow;
    [SerializeField] MiniGameHUD hud;
    [SerializeField] Entry[] entries = new Entry[]
    {
        new Entry("MiniGame0203", "강아지 쓰다듬기", "강아지를 쓰다듬어!", "드래그"),
        new Entry("MiniGame_0403", "뼈다귀 개수 세기", "뼈다귀 수만큼 눌러!", "Space"),
        new Entry("MiniGame0501", "공 튀기기", "강아지에게 공을 보내!", "A / D"),
        new Entry("MiniGame0801", "강아지 미용", "털을 빗어 줘!", "드래그"),
        new Entry("MiniGame0205", "강아지 씻기", "강아지를 씻겨 줘!", "드래그"),
        new Entry("MiniGame0206", "털 말리기", "털을 말려 줘!", "드래그"),
        new Entry("MiniGame_0302", "라면 요리", "보이는 키를 눌러!", "WASD"),
        new Entry("MiniGame0201", "피자 자르기", "피자를 잘라!", "드래그"),
        new Entry("MiniGame_0304", "간식 분류하기", "간식을 분류해!", "A W D"),
        new Entry("MiniGame_0401", "줄다리기", "빠르게 연타해!", "Space"),
        new Entry("MiniGame_0303", "청기백기", "지시에 맞춰 깃발을 들어!", "A / D"),
        new Entry("MiniGame_0402", "수영 경주", "번갈아 눌러 헤엄쳐!", "A / D"),
        new Entry("MiniGame0502", "간식 먹기", "간식을 먹어!", "A / D"),
        new Entry("MiniGame0204", "냄새 맡기", "냄새를 코로 옮겨!", "드래그"),
        new Entry("MiniGame_0405", "강아지 놀이터", "보이는 키를 눌러!", "WASD"),
        new Entry("MiniGame0202", "얼룩 닦기", "얼룩을 닦아!", "드래그"),
        new Entry("MiniGame0504", "카펫 청소", "카펫을 청소해!", "WASD"),
        new Entry("MiniGame0702", "퍼즐 맞추기", "퍼즐을 맞춰!", "드래그"),
        new Entry("MiniGame0701", "물 따르기", "5초에 맞춰 멈춰!", "클릭"),
        new Entry("MiniGame0505", "균형 잡기", "균형을 잡아!", "A / D"),
        new Entry("MiniGame0806", "마우스 미로", "미로를 통과해!", "마우스"),
        new Entry("MiniGame_0305", "사칙연산", "정답을 입력해!", "0~9"),
        new Entry("MiniGame0503", "두뇌 풀가동", "정답 문으로 가!", "A / D"),
        new Entry("MiniGame_0306", "술 따르기", "주문 순서대로 눌러!", "QWE ASD"),
        new Entry("MiniGame_0301", "액션 패링", "구간에 맞춰 눌러!", "QWE ASD"),
        new Entry("MiniGame_0404", "랜덤 줄다리기", "표시된 키를 연타해!", "WASD"),
        new Entry("MiniGame0506", "술래잡기", "강아지를 잡아!", "WASD"),
        new Entry("MiniGame_0308", "아케이드 슈팅", "피하면서 쏴!", "A D / Space"),
    };

    MiniGameSO current;
    bool pending;

    void OnEnable()
    {
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (!hud) hud = GetComponentInChildren<MiniGameHUD>(true);
        if (!flow || !hud)
        {
            Debug.LogError("MiniGameRibbon을 GameScene의 MiniGameCanvas에 추가하고 Flow와 Hud를 확인하세요.", this);
            enabled = false;
            return;
        }
        foreach (var text in hud.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.name != "GuideText" && text.name != "KeyText") continue;
            text.fontSizeMax = text.fontSize;
            text.fontSizeMin = Mathf.Min(text.fontSize, text.name == "KeyText" ? 14f : 20f);
            text.enableAutoSizing = true;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Ellipsis;
        }
        flow.OnMiniGameStarted += Begin;
        flow.OnMiniGameEnded += End;
        flow.OnStageEnded += Finish;
    }

    void OnDisable()
    {
        current = null;
        pending = false;
        if (!flow) return;
        flow.OnMiniGameStarted -= Begin;
        flow.OnMiniGameEnded -= End;
        flow.OnStageEnded -= Finish;
    }

    void Begin(MiniGameSO game)
    {
        current = game;
        pending = true;
    }

    void End(MiniGameSO game, bool success)
    {
        current = null;
        pending = false;
    }

    void Finish(StageSO stage) => End(null, true);
    void LateUpdate()
    {
        if (!pending) return;
        pending = false;
        if (!current || !hud || entries == null) return;
        foreach (var row in entries)
        {
            if (row == null || !row.useCustom || string.IsNullOrEmpty(row.id) ||
                row.id != current.MiniGameID) continue;
            hud.SetGuide(row.guideText ?? "", row.keyText ?? "");
            break;
        }
    }
}
