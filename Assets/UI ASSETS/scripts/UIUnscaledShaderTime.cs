using UnityEngine;

/// <summary>
/// Keeps the UI/TwoColorFlow animated while the game is paused (timeScale = 0).
/// Attach ONCE to the PauseMenu GameObject; do not attach to every Image.
/// Uses shader globals, so it never changes the existing Image materials.
/// </summary>
[DisallowMultipleComponent]
public sealed class UIUnscaledShaderTime : MonoBehaviour
{
    private static readonly int RealTimeId = Shader.PropertyToID("_UIFlowRealTime");
    private static readonly int UseRealTimeId = Shader.PropertyToID("_UIFlowUseRealTime");

    private void OnEnable()
    {
        Shader.SetGlobalFloat(RealTimeId, Time.unscaledTime);
        Shader.SetGlobalFloat(UseRealTimeId, 1f);
    }

    private void Update()
    {
        Shader.SetGlobalFloat(RealTimeId, Time.unscaledTime);
    }

    private void OnDisable()
    {
        Shader.SetGlobalFloat(UseRealTimeId, 0f);
    }
}
