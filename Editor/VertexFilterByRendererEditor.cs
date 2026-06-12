#nullable enable

using com.github.kvehub.vertex_filter_by_renderer;
using UnityEditor;
using UnityEngine;

namespace com.github.kvehub.vertex_filter_by_renderer.editor
{
    /// <summary>
    /// VertexFilterByRendererComponent 用カスタムエディタ。
    /// MAEditorBase / UXML には依存せず、標準 IMGUI で実装しています。
    /// </summary>
    [CustomEditor(typeof(VertexFilterByRendererComponent))]
    internal class VertexFilterByRendererEditor : Editor
    {
        private SerializedProperty _includeSubRenderers = null!;
        private SerializedProperty _invert = null!;

        private void OnEnable()
        {
            _includeSubRenderers = serializedObject.FindProperty("m_includeSubRenderers");
            _invert = serializedObject.FindProperty("m_invert");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(4);

            EditorGUILayout.LabelField("MA Vertex Filter - By Renderer", EditorStyles.boldLabel);
            EditorGUILayout.Space(2);

            EditorGUILayout.HelpBox(
                "ModularAvatarMeshCutter が指す Renderer の全頂点をフィルタします。\n" +
                "Mesh Cutter の Object フィールドで対象 Renderer を指定してください。",
                MessageType.Info);

            EditorGUILayout.Space(4);

            EditorGUILayout.PropertyField(
                _includeSubRenderers,
                new GUIContent(
                    "Include Sub-renderers",
                    "有効にすると、対象 GameObject の子孫にある全 Renderer も一括でフィルタします。"));

            EditorGUILayout.PropertyField(
                _invert,
                new GUIContent(
                    "Invert",
                    "有効にすると、対象 Renderer 以外の頂点を削除します（フィルタを反転）。"));

            serializedObject.ApplyModifiedProperties();
        }
    }
}
