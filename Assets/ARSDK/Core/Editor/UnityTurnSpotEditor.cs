using UnityEngine;
using UnityEditor;

namespace ARCeye
{
    [CustomEditor(typeof(UnityTurnSpot), true)]
    public class UnityTurnSpotEditor : Editor
    {
        private SerializedProperty m_ScriptProp;

        private static readonly string[] ModelPathFieldNames = new string[]
        {
            "TurnSpotLeft",
            "TurnSpotRight",
            "TurnSpotStraight",
            "TurnSpotUp",
            "TurnSpotDown",
            "Destination",
        };

        private static readonly string[] ModelPathLabels = new string[]
        {
            "Turn Spot Left",
            "Turn Spot Right",
            "Turn Spot Straight",
            "Turn Spot Up",
            "Turn Spot Down",
            "Destination",
        };

        // turnspot type mapping: index → type
        // 0=left, 1=right, 2=straight, 3=up, 4=down, 5=destination
        private static readonly int[] TurnSpotTypes = new int[] { 0, 1, 2, 3, 4, 5 };

        private SerializedProperty[] m_ModelPathProps;
        private SerializedProperty m_RenderingRangeProp;
        private SerializedProperty m_ActionRangeProp;
        private AMProjIndicatorInfo m_IndicatorInfo;

        void OnEnable()
        {
            m_ScriptProp = serializedObject.FindProperty("m_Script");

            m_ModelPathProps = new SerializedProperty[ModelPathFieldNames.Length];
            for (int i = 0; i < ModelPathFieldNames.Length; i++)
            {
                m_ModelPathProps[i] = serializedObject.FindProperty(ModelPathFieldNames[i]);
            }

            m_RenderingRangeProp = serializedObject.FindProperty("RenderingRange");
            m_ActionRangeProp = serializedObject.FindProperty("ActionRange");

            m_IndicatorInfo = ModelPathBrowseHelper.ParseAMProjIndicators();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(m_ScriptProp);
            }

            // Model Paths
            EditorGUILayout.LabelField("Model Paths", EditorStyles.boldLabel);

            for (int i = 0; i < m_ModelPathProps.Length; i++)
            {
                string amprojPath = m_IndicatorInfo?.GetTurnSpotAsset(TurnSpotTypes[i]);
                ModelPathBrowseHelper.DrawModelPathField(serializedObject, m_ModelPathProps[i], ModelPathLabels[i], amprojPath);
            }

            // Trigger Ranges
            // RenderingRange와 ActionRange는 v3 amproj에서만 네이티브로 전달되므로, 버전이 v3 이상으로 확인될 때만 표시한다.
            // v1, v2이거나 버전을 알 수 없으면(-1, 씬에 ARPlayGround가 없는 경우 등) 쓰이지 않는 값이라 숨긴다.
            if (ModelPathBrowseHelper.GetAMProjVersion() >= 3)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Trigger Ranges", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(m_RenderingRangeProp);
                EditorGUILayout.PropertyField(m_ActionRangeProp);

                // ActionRange가 RenderingRange 이상이면 Action이 Appearance 직후 바로 재생되므로 경고한다.
                if (m_ActionRangeProp.floatValue >= m_RenderingRangeProp.floatValue)
                {
                    EditorGUILayout.HelpBox(
                        "Action Range is not less than Rendering Range. The Action animation plays right after Appearance.",
                        MessageType.Warning);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
