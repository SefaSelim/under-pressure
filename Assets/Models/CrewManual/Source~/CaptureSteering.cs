// Records the in-game helm wheel for the handbook's "direksiyon" animation (MAIN_GDD: Mürettebat el kitabı):
// straight, turned right to the lock and back, then left, from a standing player's side of the wheel.
// Run in PLAY MODE (the wheel's grips and centre mark exist only there):
//   unity command script run --project-path . --file "Assets/Models/CrewManual/Source~/CaptureSteering.cs" --entry CaptureSteering.Start
// It writes Temp/handbook_capture/frame_NN.png over a few seconds and then done.txt; stop Play Mode afterwards and
// run make_steering_gif.py.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnderPressure.SubmarineSystems;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class CaptureSteering
{
    const int Width = 1024, Height = 640, Lock = 135, SettleFrames = 3;

    public static string Start()
    {
        if (!EditorApplication.isPlaying) return "NOT PLAYING";
        var drive = Object.FindAnyObjectByType<SubmarineDrive>();
        var rim = GameObject.Find("Helm_Bakelite_Wheel_Rim");
        if (drive == null || rim == null) return "no drive or wheel";
        string dir = Path.GetFullPath("Temp/handbook_capture");
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(dir);

        // (angle, side shown) per frame: the same order as make_steering_gif.py reads.
        var frames = new List<(float angle, int side)>();
        foreach (int side in new[] { 1, -1 })
        {
            float Ease(float k) => 0.5f - 0.5f * Mathf.Cos(Mathf.PI * k);
            for (int i = 0; i < 2; i++) frames.Add((0f, 0));
            for (int i = 1; i <= 8; i++) frames.Add((side * Lock * Ease(i / 8f), side));
            for (int i = 0; i < 4; i++) frames.Add((side * Lock, side));
            for (int i = 1; i <= 6; i++) frames.Add((side * Lock * (1f - Ease(i / 6f)), 0));
        }

        Vector3 centre = rim.GetComponent<Renderer>().bounds.center;
        var go = new GameObject("HandbookCaptureCamera") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>();
        if (Camera.main != null)
        {
            cam.CopyFrom(Camera.main);
            cam.GetUniversalAdditionalCameraData().renderPostProcessing =
                Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing;
        }
        cam.enabled = false;
        cam.fieldOfView = 26f;
        cam.nearClipPlane = 0.05f;
        cam.transform.position = centre + new Vector3(0f, 0.27f, -1.33f);
        cam.transform.LookAt(centre + new Vector3(0f, 0.015f, 0f));
        var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = target;

        var list = "";
        int index = 0, setAt = -1;
        void Step()
        {
            if (!EditorApplication.isPlaying || index >= frames.Count)
            {
                EditorApplication.update -= Step;
                if (drive != null) drive.SetPreview(HelmControlId.Wheel, false, 0f);
                cam.targetTexture = null;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(target);
                File.WriteAllText(Path.Combine(dir, "done.txt"), list);
                return;
            }
            if (setAt < 0)
            {
                drive.SetPreview(HelmControlId.Wheel, true, frames[index].angle);
                setAt = Time.frameCount;
                return;
            }
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount - setAt < SettleFrames) return;
            cam.Render();
            var shot = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            shot.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            shot.Apply();
            RenderTexture.active = previous;
            File.WriteAllBytes(Path.Combine(dir, $"frame_{index:00}.png"), shot.EncodeToPNG());
            Object.DestroyImmediate(shot);
            list += index.ToString() + " " + frames[index].side + " " + frames[index].angle.ToString("F1", CultureInfo.InvariantCulture) + "\n";
            index++;
            setAt = -1;
        }
        EditorApplication.update += Step;
        return "recording " + frames.Count + " frames to " + dir;
    }
}
