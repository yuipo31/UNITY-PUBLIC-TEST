using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class SmokeProbe : MonoBehaviour
{
    private bool alternate;
    private void Update() => transform.Rotate(Vector3.up, 28f * Time.deltaTime, Space.World);
    private void OnGUI()
    {
        bool urp = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
        GUI.Label(new Rect(26,22,650,40), urp ? "UNITY-LAB · URP ACTIVE" : "UNITY-LAB · URP NOT ACTIVE");
        if (GUI.Button(new Rect(26,70,200,65), "LIGHT TEST"))
        {
            alternate = !alternate;
            Camera.main.backgroundColor = alternate ? new Color(.26f,.11f,.22f) : new Color(.055f,.14f,.22f);
        }
    }
}
