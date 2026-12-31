#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ChapterBgmManager))]
public sealed class ChapterBgmInspector : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var music = serializedObject.FindProperty("musicReference");
        var effects = serializedObject.FindProperty("effectsReference");
        EditorGUILayout.LabelField("기존 AudioManager 연결", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(music, new GUIContent("BGM 소스"));
        EditorGUILayout.PropertyField(effects, new GUIContent("SE 소스"));
        if (!music.objectReferenceValue || !effects.objectReferenceValue ||
            music.objectReferenceValue == effects.objectReferenceValue)
            EditorGUILayout.HelpBox("AudioManager의 서로 다른 Bgm Source와 Se Source를 연결하세요.", MessageType.Warning);
        if (GUILayout.Button("AudioManager에서 다시 가져오기"))
        {
            var manager = ((ChapterBgmManager)target).GetComponent<AudioManager>();
            var other = new SerializedObject(manager);
            music.objectReferenceValue = other.FindProperty("bgmSource")?.objectReferenceValue;
            effects.objectReferenceValue = other.FindProperty("seSource")?.objectReferenceValue;
        }
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("챕터별 배경음악", EditorStyles.boldLabel);
        var list = serializedObject.FindProperty("chapters");
        if (list.arraySize != 10) list.arraySize = 10;
        for (int i = 0; i < 10; i++)
            EditorGUILayout.PropertyField(list.GetArrayElementAtIndex(i), new GUIContent($"Chapter {i + 1:00}"));
        var mode = serializedObject.FindProperty("transition");
        EditorGUILayout.PropertyField(mode, new GUIContent("전환 방식"));
        if (mode.enumValueIndex != 0)
            EditorGUILayout.PropertyField(serializedObject.FindProperty("seconds"), new GUIContent("한 곡당 전환 시간 (초)"));
        serializedObject.ApplyModifiedProperties();
    }
}

[CustomEditor(typeof(MiniGameSound))]
public sealed class ChristmasSoundInspector : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.LabelField("배경음악", EditorStyles.boldLabel);
        var mode = serializedObject.FindProperty("mode");
        EditorGUILayout.PropertyField(mode, new GUIContent("BGM 모드"));
        if (mode.enumValueIndex == 0 || mode.enumValueIndex == 2)
        {
            var clip = serializedObject.FindProperty("bgm");
            EditorGUILayout.PropertyField(clip, new GUIContent("전용 BGM"));
            if (mode.enumValueIndex == 2 && !clip.objectReferenceValue)
                EditorGUILayout.HelpBox("곡을 넣지 않으면 챕터 음악이 유지됩니다.", MessageType.Info);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("마우스 효과음 · 왼쪽 버튼", EditorStyles.boldLabel);
        var mouse = serializedObject.FindProperty("mouse");
        void Slot(string name, string label) =>
            EditorGUILayout.PropertyField(mouse.FindPropertyRelative(name), new GUIContent(label));
        Slot("area", "입력 영역 (선택)");
        if (mouse.FindPropertyRelative("area").objectReferenceValue)
        {
            Slot("areaCamera", "UI 카메라 (Overlay는 비움)");
            Slot("hover", "영역에 들어올 때");
        }
        else EditorGUILayout.HelpBox("영역을 비우면 게임 중 화면 전체에 반응합니다.", MessageType.Info);
        Slot("click", "클릭 (드래그 제외)");
        Slot("down", "누르는 순간");
        Slot("hold", "누르고 있기 ↻");
        Slot("release", "떼는 순간");
        Slot("dragStart", "드래그 시작");
        Slot("dragging", "드래그 중 ↻");
        Slot("dragEnd", "드래그 끝");
        Slot("dragPixels", "드래그 기준 (px)");
        Slot("holdDelay", "누르고 있기 기준 (초)");
        EditorGUILayout.HelpBox("↻는 반복 재생됩니다. 같은 동작에 여러 칸을 채우면 소리가 겹칠 수 있습니다.", MessageType.Info);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("키보드 효과음", EditorStyles.boldLabel);
        var groups = serializedObject.FindProperty("keyboardSE");
        for (int i = 0; i < groups.arraySize; i++)
        {
            var group = groups.GetArrayElementAtIndex(i);
            var preset = group.FindPropertyRelative("preset");
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.PropertyField(preset, new GUIContent($"키 묶음 {i + 1}"));
            if (preset.enumValueIndex == (int)MiniGameSound.KeyPreset.직접선택)
                EditorGUILayout.PropertyField(group.FindPropertyRelative("keys"), new GUIContent("사용할 키 목록"), true);
            EditorGUILayout.PropertyField(group.FindPropertyRelative("down"), new GUIContent("누를 때 · 연타"));
            EditorGUILayout.PropertyField(group.FindPropertyRelative("hold"), new GUIContent("누르는 동안 ↻"));
            EditorGUILayout.PropertyField(group.FindPropertyRelative("up"), new GUIContent("모두 뗄 때"));
            EditorGUILayout.PropertyField(group.FindPropertyRelative("cooldown"), new GUIContent("연타 최소 간격 (초)"));
            bool remove = GUILayout.Button("이 묶음 삭제");
            EditorGUILayout.EndVertical();
            if (remove) { groups.DeleteArrayElementAtIndex(i); break; }
        }
        void AddGroup(MiniGameSound.KeyPreset choice)
        {
            int index = groups.arraySize;
            groups.arraySize = index + 1;
            var item = groups.GetArrayElementAtIndex(index);
            item.FindPropertyRelative("preset").enumValueIndex = (int)choice;
            item.FindPropertyRelative("keys").arraySize = 0;
            item.FindPropertyRelative("down").objectReferenceValue = null;
            item.FindPropertyRelative("hold").objectReferenceValue = null;
            item.FindPropertyRelative("up").objectReferenceValue = null;
            item.FindPropertyRelative("cooldown").floatValue = choice == MiniGameSound.KeyPreset.숫자전체 ? 0f : 0.04f;
        }
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ 연타")) AddGroup(MiniGameSound.KeyPreset.스페이스);
        if (GUILayout.Button("+ 이동")) AddGroup(MiniGameSound.KeyPreset.WASD);
        if (GUILayout.Button("+ 숫자")) AddGroup(MiniGameSound.KeyPreset.숫자전체);
        if (GUILayout.Button("+ 직접")) AddGroup(MiniGameSound.KeyPreset.직접선택);
        EditorGUILayout.EndHorizontal();
        if (groups.arraySize > 0)
            EditorGUILayout.HelpBox("연타·숫자는 '누를 때', 이동은 '누르는 동안'에 음원을 넣으세요. Esc는 제외됩니다. 같은 키가 여러 묶음에 있으면 함께 재생됩니다.", MessageType.Info);
        EditorGUILayout.Space();
        var se = serializedObject.FindProperty("se");
        EditorGUILayout.PropertyField(se, new GUIContent("기타 SE · 진행도 / 이동 / 회전 / 직접 호출"), true);
        serializedObject.ApplyModifiedProperties();
    }
}
#endif
