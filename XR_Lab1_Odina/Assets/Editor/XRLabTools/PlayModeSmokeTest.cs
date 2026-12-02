using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace XRLabTools
{
    /// <summary>
    /// Opens every scene in Build Settings, plays it for a few seconds and records every error /
    /// exception logged (deduplicated, with counts) to Logs/XRLab_PlayModeSmoke.txt.
    /// Menu: XR Lab Tools > Play-Mode Smoke Test (all lab scenes). Batch: -executeMethod XRLabTools.PlayModeSmokeTest.Batch
    /// Domain reload is switched off for the duration (restored at the end) so this runner survives Play mode.
    /// </summary>
    public static class PlayModeSmokeTest
    {
        const double SecondsPerScene = 5.0;
        static readonly string ReportPath = "Logs/XRLab_PlayModeSmoke.txt";

        static List<string> scenes;
        static int index;
        static double phaseStart;
        static Phase phase;
        static bool batch;
        static bool prevOptionsEnabled;
        static EnterPlayModeOptions prevOptions;
        static readonly Dictionary<string, int> messages = new();
        static readonly StringBuilder report = new();
        static int totalScenesWithErrors;

        enum Phase { Open, WaitEnter, Playing, WaitExit, Done }

        [MenuItem("XR Lab Tools/Play-Mode Smoke Test (all lab scenes)", priority = 40)]
        public static void Run() => Start(false);

        public static void Batch() => Start(true);

        static void Start(bool isBatch)
        {
            batch = isBatch;
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
            index = 0;
            phase = Phase.Open;
            report.Clear();
            totalScenesWithErrors = 0;
            prevOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled;
            prevOptions = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
            Application.logMessageReceivedThreaded += OnLog;
            EditorApplication.update += Tick;
            report.AppendLine($"XR Lab play-mode smoke test — {System.DateTime.Now:yyyy-MM-dd HH:mm} — {Application.platform}, {SecondsPerScene}s per scene");
        }

        static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (phase != Phase.Playing && phase != Phase.WaitEnter) return;
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            string firstFrame = stackTrace?.Split('\n').FirstOrDefault(l => !string.IsNullOrWhiteSpace(l))?.Trim() ?? "";
            string key = $"[{type}] {condition.Split('\n')[0]}" + (type == LogType.Exception && firstFrame.Length > 0 ? $"  @ {firstFrame}" : "");
            lock (messages) { messages[key] = messages.TryGetValue(key, out var n) ? n + 1 : 1; }
        }

        static void Tick()
        {
            double now = EditorApplication.timeSinceStartup;
            switch (phase)
            {
                case Phase.Open:
                    if (index >= scenes.Count) { Finish(); return; }
                    EditorSceneManager.OpenScene(scenes[index], OpenSceneMode.Single);
                    lock (messages) messages.Clear();
                    phase = Phase.WaitEnter;
                    phaseStart = now;
                    EditorApplication.isPlaying = true;
                    break;
                case Phase.WaitEnter:
                    if (EditorApplication.isPlaying) { phase = Phase.Playing; phaseStart = now; }
                    else if (now - phaseStart > 60) { report.AppendLine($"\n## {scenes[index]}\n  (could not enter Play mode)"); index++; phase = Phase.Open; }
                    break;
                case Phase.Playing:
                    if (now - phaseStart >= SecondsPerScene)
                    {
                        WriteSceneResult();
                        EditorApplication.isPlaying = false;
                        phase = Phase.WaitExit;
                        phaseStart = now;
                    }
                    break;
                case Phase.WaitExit:
                    if (!EditorApplication.isPlaying) { index++; phase = Phase.Open; }
                    break;
            }
        }

        static void WriteSceneResult()
        {
            report.AppendLine($"\n## {scenes[index]}  (frames: {Time.frameCount})");
            lock (messages)
            {
                if (messages.Count == 0) { report.AppendLine("  OK — no errors or exceptions"); Flush(); return; }
                totalScenesWithErrors++;
                foreach (var kv in messages.OrderByDescending(k => k.Value))
                    report.AppendLine($"  {kv.Value,6}×  {kv.Key}");
            }
            Flush(); // written after every scene, so a crash later still leaves the results so far
        }

        static void Flush()
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText(ReportPath, report.ToString());
        }

        static void Finish()
        {
            phase = Phase.Done;
            EditorApplication.update -= Tick;
            Application.logMessageReceivedThreaded -= OnLog;
            EditorSettings.enterPlayModeOptionsEnabled = prevOptionsEnabled;
            EditorSettings.enterPlayModeOptions = prevOptions;
            report.AppendLine($"\nScenes with errors: {totalScenesWithErrors} / {scenes.Count}");
            Flush();
            Debug.Log("[XRLab] Smoke test finished -> " + ReportPath + "\n" + report);
            if (batch) EditorApplication.Exit(0);
        }
    }
}
