#nullable enable

using System;
using System.Collections.Generic;
using com.github.kvehub.vertex_filter_by_renderer;
using nadena.dev.modular_avatar.core;
using nadena.dev.modular_avatar.core.editor;
using nadena.dev.modular_avatar.core.vertex_filters;
using nadena.dev.ndmf.preview;
using UnityEngine;
using Unity.Collections;
using Unity.Jobs;

namespace com.github.kvehub.vertex_filter_by_renderer.editor
{
    /// <summary>
    /// VertexFilterByRendererComponent に対応する IVertexFilter / IMeshSelector 実装。
    ///
    /// MA 1.17: IVertexFilter を実装し、頂点単位で MarkFilteredVertices を行う。
    /// MA 1.18+: IMeshSelector を実装し、プリミティブ単位で MarkFilteredPrimitives を行う。
    ///
    /// [ProvidesVertexFilter] 属性を持つクラスを VertexFilterRegistry がリフレクションで
    /// 自動検出し、コンストラクタ (TComponent, ComputeContext) を呼び出します。
    /// </summary>
    [ProvidesVertexFilter(typeof(VertexFilterByRendererComponent))]
    internal sealed class VertexFilterByRenderer : IMeshSelector
    {
        // --- フィルタの同一性判定に使うデータ ---
        private readonly bool _includeSubRenderers;
        private readonly bool _invert;

        // 対象 Renderer のインスタンス ID セット（プレビュー解決済み）
        private readonly HashSet<int> _targetRendererInstanceIds;

        // ---- コンストラクタ (VertexFilterRegistry から呼ばれる) ----
        public VertexFilterByRenderer(VertexFilterByRendererComponent component, ComputeContext context)
        {
            (_includeSubRenderers, _invert) = context.Observe(
                component,
                c => (c.IncludeSubRenderers, c.Invert));

            _targetRendererInstanceIds = ResolveTargetRenderers(component, context);
        }

        // ---- 対象 Renderer かどうかの判定ヘルパー ----

        private bool IsTargetRenderer(Renderer renderer)
        {
            var rendererToCheck = renderer;

            // NDMF プレビューでは proxy オブジェクトが使われるため元の GameObject を取得
            var originalGo = NDMFPreview.GetOriginalObjectForProxy(renderer.gameObject);
            if (originalGo != null && originalGo.TryGetComponent<Renderer>(out var origRenderer))
            {
                rendererToCheck = origRenderer;
            }

            bool isTarget = _targetRendererInstanceIds.Contains(rendererToCheck.GetInstanceID());
            return _invert ? !isTarget : isTarget;
        }

        // ---- Observe ----

        public void Observe(ComputeContext context)
        {
            // コンストラクタで登録済み
        }

        // ===== MA 1.18+ : IMeshSelector =====

        public bool Equals(IMeshSelector? other)
        {
            if (other is not VertexFilterByRenderer o) return false;
            if (o._includeSubRenderers != _includeSubRenderers) return false;
            if (o._invert != _invert) return false;
            if (o._targetRendererInstanceIds.Count != _targetRendererInstanceIds.Count) return false;
            foreach (var id in _targetRendererInstanceIds)
            {
                if (!o._targetRendererInstanceIds.Contains(id)) return false;
            }
            return true;
        }

        public JobHandle MarkFilteredPrimitives(MeshSelectorJob job, int submesh, NativeSlice<bool> selectedPrimitives)
        {
            if (!IsTargetRenderer(job.ReferenceRenderer))
                return default;

            // 全プリミティブをマーク
            return job.MarkPrimitivesFromVertexIndices(
                this,
                () =>
                {
                    var mesh = job.OriginalMesh;
                    var vertexMask = new NativeArray<bool>(mesh.vertexCount, Allocator.TempJob);
                    // 全頂点を true に設定
                    for (int i = 0; i < vertexMask.Length; i++)
                        vertexMask[i] = true;
                    return (vertexMask, default);
                },
                VertexSelectionMode.AnyVertex,
                submesh,
                selectedPrimitives
            );
        }

        /// <summary>
        /// 対象 Renderer に属する全頂点を filtered[i] = true にする。
        /// _invert が true の場合は逆に、対象外頂点を true にする。
        /// </summary>
        public void MarkFilteredVertices(Renderer renderer, Mesh mesh, bool[] filtered)
        {
            if (!IsTargetRenderer(renderer)) return;

            for (int i = 0; i < filtered.Length; i++)
            {
                filtered[i] = true;
            }
        }

        // ---- Equals / GetHashCode (共通) ----

        public override bool Equals(object? obj)
        {
            return Equals(obj as IMeshSelector);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(typeof(VertexFilterByRenderer));
            hash.Add(_includeSubRenderers);
            hash.Add(_invert);
            // セットの順序に依存しないハッシュ
            int setHash = 0;
            foreach (var id in _targetRendererInstanceIds) setHash ^= id.GetHashCode();
            hash.Add(setHash);
            return hash.ToHashCode();
        }

        public override string ToString()
            => $"VertexFilterByRenderer(ids=[{string.Join(",", _targetRendererInstanceIds)}], invert={_invert})";

        // ---- ヘルパー ----

        /// <summary>
        /// ModularAvatarMeshCutter.Object が指す Renderer、および
        /// includeSubRenderers が true なら子孫の全 Renderer を解決する。
        /// </summary>
        private static HashSet<int> ResolveTargetRenderers(
            VertexFilterByRendererComponent component,
            ComputeContext context)
        {
            var result = new HashSet<int>();

            if (!component.TryGetComponent<ModularAvatarMeshCutter>(out var cutter)) return result;

            var objRef = context.Observe(cutter, c => c.Object);
            var targetGo = objRef?.Get(cutter);
            if (targetGo == null) return result;

            context.Observe(cutter, c => c.Object.referencePath); // パス変更を監視

            if (component.IncludeSubRenderers)
            {
                // 対象 GameObject の自身＋子孫にある全 Renderer
                foreach (var r in targetGo.GetComponentsInChildren<Renderer>(includeInactive: true))
                {
                    result.Add(r.GetInstanceID());
                }
            }
            else
            {
                // 対象 GameObject 自身の Renderer のみ
                if (targetGo.TryGetComponent<Renderer>(out var r))
                {
                    result.Add(r.GetInstanceID());
                }
            }

            return result;
        }
    }
}
