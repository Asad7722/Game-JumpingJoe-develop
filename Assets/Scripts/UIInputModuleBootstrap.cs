using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// The scene ships with a legacy StandaloneInputModule. On WebGL the browser reports touch
/// support even on desktop, so the legacy module takes the touch path and mouse clicks never
/// reach the UI. The Input System module handles mouse, touch and pen through the same pointer
/// path, so we swap it in at startup instead of editing every scene by hand.
/// </summary>
public static class UIInputModuleBootstrap {

#if ENABLE_INPUT_SYSTEM
	// AfterSceneLoad fires once per app start, but restarting reloads the scene, which brings the
	// serialized legacy module back on a fresh EventSystem. Re-run the swap on every scene load.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	static void install() {
		SceneManager.sceneLoaded -= onSceneLoaded;
		SceneManager.sceneLoaded += onSceneLoaded;
		replaceLegacyModule();
	}

	static void onSceneLoaded(Scene scene, LoadSceneMode mode) {
		replaceLegacyModule();
	}

	static void replaceLegacyModule() {
		var eventSystem = Object.FindFirstObjectByType<EventSystem>();
		if (eventSystem == null)
			return;

		if (eventSystem.GetComponent<InputSystemUIInputModule>() != null)
			return;

		foreach (var legacy in eventSystem.GetComponents<BaseInputModule>()) {
			if (legacy is InputSystemUIInputModule)
				continue;
			legacy.enabled = false;
			Object.Destroy(legacy);
		}

		var module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
		module.AssignDefaultActions();
	}
#endif
}
