#nullable enable

using JetBrains.Annotations;
using nadena.dev.modular_avatar.core;
using nadena.dev.modular_avatar.core.vertex_filters;
using UnityEngine;

namespace com.github.kvehub.vertex_filter_by_renderer
{
    /// <summary>
    /// MA Vertex Filter の拡張コンポーネント。
    /// 同一 GameObject 上の ModularAvatarMeshCutter が参照している Renderer
    /// 全体（全頂点）をフィルタ対象として選択します。
    ///
    /// 使い方：
    ///   1. MA Mesh Cutter コンポーネントを持つ GameObject に追加する。
    ///   2. "Include Sub-renderers" を有効にすると、対象 Renderer の
    ///      子階層にある Renderer も一括でフィルタします。
    ///   3. "Invert" を有効にすると、選択を反転（対象外の頂点を削除）します。
    /// </summary>
    [PublicAPI]
    [AddComponentMenu("Modular Avatar/Vertex Filters/MA Vertex Filter - By Renderer")]
    [HelpURL("https://modular-avatar.nadena.dev/docs/reference/reaction/mesh-cutter?lang=auto")]
    [RequireComponent(typeof(ModularAvatarMeshCutter))]
    public class VertexFilterByRendererComponent : AvatarTagComponent, IVertexFilterBehavior
    {
        /// <summary>
        /// true のとき、対象 Renderer の子孫にある全 Renderer も包含してフィルタします。
        /// false のとき、ModularAvatarMeshCutter.Object が指すただ一つの Renderer のみ対象とします。
        /// </summary>
        [SerializeField]
        [Tooltip("有効にすると、対象 Renderer の子孫にある全 Renderer も一括でフィルタします。")]
        internal bool m_includeSubRenderers = false;

        /// <summary>
        /// true のとき、フィルタ結果を反転します（対象 Renderer に属する頂点を残し、それ以外を削除）。
        /// false (デフォルト) のとき、対象 Renderer に属する頂点を削除します。
        /// </summary>
        [SerializeField]
        [Tooltip("有効にすると、フィルタを反転します（対象 Renderer の頂点を保持し、それ以外を削除）。")]
        internal bool m_invert = false;

        public bool IncludeSubRenderers
        {
            get => m_includeSubRenderers;
            set => m_includeSubRenderers = value;
        }

        public bool Invert
        {
            get => m_invert;
            set => m_invert = value;
        }
    }
}
