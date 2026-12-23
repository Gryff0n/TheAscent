using UnityEngine;
using Cinemachine;

[SaveDuringPlay]
[ExecuteAlways]
public class PixelPerfectCinemachineExtension : CinemachineExtension
{
    public float pixelsPerUnit = 16f;
    public float zoom = 1f;

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        if (stage == CinemachineCore.Stage.Finalize)
        {
            float unitsPerPixel = 1f / (pixelsPerUnit * zoom);

            Vector3 pos = state.RawPosition;
            pos.x = Mathf.Round(pos.x / unitsPerPixel) * unitsPerPixel;
            pos.y = Mathf.Round(pos.y / unitsPerPixel) * unitsPerPixel;

            state.RawPosition = pos;
        }
    }
}
