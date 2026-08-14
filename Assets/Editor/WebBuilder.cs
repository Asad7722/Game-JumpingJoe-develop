using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebBuilder {

	const string OUTPUT_DIR = "webBuild";

	/// <summary>
	/// Build for a static host that cannot set Content-Encoding on .br files (GitHub Pages).
	/// Decompression fallback makes the loader unpack Brotli in JS instead of relying on headers.
	/// Pass -buildOutput &lt;absolute path&gt; to override the output directory.
	/// </summary>
	public static void BuildWebGLForStaticHost() {
		PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
		PlayerSettings.WebGL.decompressionFallback = true;
		BuildWebGL();
	}

	public static void BuildWebGL() {
		var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		if (scenes.Length == 0) {
			Debug.LogError("[Build] No enabled scenes in EditorBuildSettings");
			EditorApplication.Exit(2);
			return;
		}

		var output = readOutputArg() ?? Path.Combine(Directory.GetCurrentDirectory(), OUTPUT_DIR);
		Debug.Log("[Build] target=WebGL scenes=" + scenes.Length + " output=" + output);

		var options = new BuildPlayerOptions {
			scenes = scenes,
			locationPathName = output,
			target = BuildTarget.WebGL,
			options = BuildOptions.None
		};

		var report = BuildPipeline.BuildPlayer(options);
		var summary = report.summary;
		Debug.Log("[Build] done: result=" + summary.result + " errors=" + summary.totalErrors + " size=" + summary.totalSize);

		if (summary.result != BuildResult.Succeeded)
			EditorApplication.Exit(1);
	}

	static string readOutputArg() {
		var args = System.Environment.GetCommandLineArgs();
		for (int i = 0; i < args.Length - 1; i++)
			if (args[i] == "-buildOutput")
				return args[i + 1];
		return null;
	}
}
