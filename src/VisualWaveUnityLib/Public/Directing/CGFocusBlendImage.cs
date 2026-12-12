using UnityEngine;
using UnityEngine.UI;


namespace VisualWaveUnityLib
{
    /// <summary>The incoming video crop fades in from left to right, independently of the canvas resolution.</summary>
    public sealed class CGFocusBlendImage : RawImage
    {
        // The sweep crosses the screen in 0.9 s. Outside the band each pixel shows a single shot.
        private const float EdgeTravelTime = 0.90f;
        private const float BlendWidthFraction = 0.40f;
        private const float LocalFadeTime = EdgeTravelTime * BlendWidthFraction;
        internal const float Duration = EdgeTravelTime + LocalFadeTime;
        private float m_blendTime;

        internal void SetBlendTime(float seconds)
        {
            m_blendTime = seconds;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            base.OnPopulateMesh(mesh);
            if (mesh.currentVertCount != 4) return;

            // Keep RawImage's pixel-adjusted positions and video texture UVs.
            UIVertex bottom = default, top = default, right = default;
            mesh.PopulateUIVertex(ref bottom, 0);
            mesh.PopulateUIVertex(ref top, 1);
            mesh.PopulateUIVertex(ref right, 3);
            mesh.Clear();

            float leftX = bottom.position.x;
            float leftU = bottom.uv0.x;
            byte opacity = bottom.color.a;
            void AddColumn(float x)
            {
                float mix = Mathf.Clamp01((m_blendTime - x * EdgeTravelTime) / LocalFadeTime);
                bottom.color.a = top.color.a = (byte)Mathf.RoundToInt(opacity * mix);
                bottom.position.x = top.position.x = Mathf.Lerp(leftX, right.position.x, x);
                bottom.uv0.x = top.uv0.x = Mathf.Lerp(leftU, right.uv0.x, x);
                int i = mesh.currentVertCount;
                mesh.AddVert(bottom);
                mesh.AddVert(top);
                if (i > 0)
                {
                    mesh.AddTriangle(i - 2, i - 1, i + 1);
                    mesh.AddTriangle(i + 1, i, i - 2);
                }
            }

            AddColumn(0f);
            float opaqueEnd = (m_blendTime - LocalFadeTime) / EdgeTravelTime;
            float clearStart = m_blendTime / EdgeTravelTime;
            if (opaqueEnd > 0f && opaqueEnd < 1f) AddColumn(opaqueEnd);
            if (clearStart > 0f && clearStart < 1f) AddColumn(clearStart);
            AddColumn(1f);
        }
    }
}
