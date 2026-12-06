using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TheLastHome.EditorScripts
{
    public static class WebGLBuildMenu
    {
        [MenuItem("Build/Build WebGL")]
        public static void BuildWebGLFromMenu()
        {
            BuildWebGL(exitOnComplete: false);
        }

        public static void BuildWebGLBatch()
        {
            BuildWebGL(exitOnComplete: true);
        }

        private static void BuildWebGL(bool exitOnComplete)
        {
            var scenes = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && !string.IsNullOrEmpty(scene.path))
                {
                    scenes.Add(scene.path);
                }
            }

            if (scenes.Count == 0)
            {
                Debug.LogError("[WebGLBuildMenu] No enabled scenes in EditorBuildSettings.");
                if (exitOnComplete) EditorApplication.Exit(1);
                return;
            }

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDir = Path.Combine(projectRoot, "Builds", "WebGL");
            Directory.CreateDirectory(outputDir);

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes.ToArray(),
                locationPathName = outputDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            Debug.Log($"[WebGLBuildMenu] Starting WebGL build with {scenes.Count} scenes -> {outputDir}");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[WebGLBuildMenu] Build result: {summary.result}, errors: {summary.totalErrors}, warnings: {summary.totalWarnings}, size: {summary.totalSize} bytes, time: {summary.totalTime}");

            bool ok = summary.result == BuildResult.Succeeded;
            if (exitOnComplete)
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }
    }
}
