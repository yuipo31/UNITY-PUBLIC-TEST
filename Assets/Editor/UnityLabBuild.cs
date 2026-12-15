using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class UnityLabBuild
{
    private const string ScenePath = "Assets/Scenes/Smoke.unity";
    private const string AppId = "com.unitylab001.smoke";
    public static void PreExport()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Unity Lab smoke requires Android.");

        PlayerSettings.productName = "Unity Lab · Build Smoke";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppId);
        PlayerSettings.bundleVersion = "0.0.1";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        EditorUserBuildSettings.buildAppBundle = false;

        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/LabRenderer.asset");
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, "Assets/LabRenderer.asset");
        }
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/LabPipeline.asset");
        if (pipeline == null)
        {
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, "Assets/LabPipeline.asset");
        }
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = null;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Camera", typeof(Camera)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.055f,.14f,.22f);
        camera.transform.SetPositionAndRotation(new Vector3(3,2,-5), Quaternion.Euler(12,-29,0));
        var sun = new GameObject("Key light", typeof(Light)).GetComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.4f;
        sun.transform.rotation = Quaternion.Euler(44,-40,0);
        var subject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        subject.AddComponent<SmokeProbe>();
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) throw new InvalidOperationException("Universal Render Pipeline/Lit shader missing.");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/LabTarget.mat");
        if (material == null)
        {
            material = new Material(lit);
            material.SetColor("_BaseColor", new Color(.10f,.78f,.63f));
            AssetDatabase.CreateAsset(material, "Assets/LabTarget.mat");
        }
        subject.GetComponent<MeshRenderer>().sharedMaterial = material;
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new InvalidOperationException("Smoke scene did not save.");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("UNITY_LAB_SMOKE: URP active, IL2CPP ARM64, standalone APK");
    }
}
