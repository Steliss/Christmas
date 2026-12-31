#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MiniGameRibbon))]
public sealed class MiniGameRibbonEditor : Editor
{
    string query = "";
    bool advanced;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var list = serializedObject.FindProperty("entries");
        EditorGUILayout.HelpBox("재생을 멈춘 상태에서 수정 후 씬을 저장하세요. 조작키 문구는 안내용입니다.", MessageType.Info);
        query = EditorGUILayout.TextField("검색 (이름 / ID)", query);
        advanced = EditorGUILayout.Foldout(advanced, "연결 설정 (실행 시 자동)", true);
        if (advanced)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("flow"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("hud"));
        }
        int visible = 0;
        for (int i = 0; i < list.arraySize; ++i)
        {
            var row = list.GetArrayElementAtIndex(i);
            var id = row.FindPropertyRelative("id");
            var title = row.FindPropertyRelative("title");
            var guide = row.FindPropertyRelative("guideText");
            var key = row.FindPropertyRelative("keyText");
            var use = row.FindPropertyRelative("useCustom");
            string label = title.stringValue + "   " + id.stringValue;
            if ((label+" "+guide.stringValue+" "+key.stringValue).IndexOf(query.Trim(), System.StringComparison.OrdinalIgnoreCase)<0) continue;
            visible++;
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            row.isExpanded = EditorGUILayout.Foldout(row.isExpanded, label, true);
            if (row.isExpanded)
            {
                EditorGUILayout.PropertyField(use, new GUIContent("직접 설정 사용"));
                using (new EditorGUI.DisabledScope(!use.boolValue))
                {
                    EditorGUILayout.PropertyField(guide, new GUIContent("Guide Text", "왼쪽 안내 문구"));
                    EditorGUILayout.PropertyField(key, new GUIContent("Key Text", "오른쪽 키캡 문구"));
                }
                if (guide.stringValue.Length > 18 || key.stringValue.Length > 12)
                    EditorGUILayout.HelpBox("긴 문구는 리본에서 잘릴 수 있어요.", MessageType.Warning);
                if (advanced)
                {
                    EditorGUILayout.PropertyField(title, new GUIContent("목록 이름"));
                    EditorGUILayout.PropertyField(id, new GUIContent("Mini Game ID"));
                    if (GUILayout.Button("목록에서 제거"))
                    {
                        list.DeleteArrayElementAtIndex(i);
                        EditorGUILayout.EndVertical();
                        break;
                    }
                }
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.LabelField($"표시 {visible} / 전체 {list.arraySize}");
        if (advanced && GUILayout.Button("미니게임 추가"))
        {
            query = "";
            int i = list.arraySize++;
            var row = list.GetArrayElementAtIndex(i);
            foreach (var field in new[]{"id","guideText","keyText"})
                row.FindPropertyRelative(field).stringValue = "";
            row.FindPropertyRelative("title").stringValue = "새 게임";
            row.FindPropertyRelative("useCustom").boolValue = true;
            row.isExpanded = true;
        }
        serializedObject.ApplyModifiedProperties();
    }
}
#endif
