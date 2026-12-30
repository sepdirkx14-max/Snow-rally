using UnityEngine;
using UnityEngine.UI;

public class SnowRallyBootstrap : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 2;
        QualitySettings.shadowResolution = ShadowResolution.Medium;
        QualitySettings.shadowDistance = 65;
        QualitySettings.lodBias = 1.2f;
        QualitySettings.maximumLODLevel = 0;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.48f,.62f,.76f);
        RenderSettings.ambientEquatorColor = new Color(.42f,.48f,.55f);
        RenderSettings.ambientGroundColor = new Color(.24f,.28f,.32f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.72f,.82f,.9f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = .009f;

        var sunObj = new GameObject("Winter Sun");
        var sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.shadows = LightShadows.Soft;
        sunObj.transform.rotation = Quaternion.Euler(38,-30,0);

        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.fieldOfView = 62;
        cam.nearClipPlane = .1f;
        cam.farClipPlane = 450;
        camObj.AddComponent<AudioListener>();

        var gameObj = new GameObject("Snow Rally Game");
        var game = gameObj.AddComponent<SnowRallyRuntime>();
        game.cameraTransform = camObj.transform;

        var canvasObj = new GameObject("HUD");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        game.hud = MakeText(canvasObj.transform, "", 24, TextAnchor.UpperCenter, new Vector2(.5f,.96f), new Vector2(850,90));
        game.overlay = MakeText(canvasObj.transform, "", 42, TextAnchor.MiddleCenter, new Vector2(.5f,.5f), new Vector2(850,180));
    }

    Text MakeText(Transform parent,string value,int size,TextAnchor anchor,Vector2 pos,Vector2 dimensions)
    {
        var o=new GameObject("Text"); o.transform.SetParent(parent,false);
        var t=o.AddComponent<Text>(); t.text=value;
        t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize=size; t.alignment=anchor; t.color=Color.white;
        var r=t.rectTransform; r.anchorMin=pos; r.anchorMax=pos;
        r.anchoredPosition=Vector2.zero; r.sizeDelta=dimensions;
        return t;
    }
}
