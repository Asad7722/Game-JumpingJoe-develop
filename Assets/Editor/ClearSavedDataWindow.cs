using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Games.JumpingJoe;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace Games.JumpingJoe.EditorTools
{
    /// <summary>
    /// Wipes local save state so the editor behaves like a first-time install -- the same state a
    /// fresh incognito browser profile starts from. Clears JsonPrefs (preferences.json in
    /// persistentDataPath), PlayerPrefs, or both.
    /// </summary>
    public class ClearSavedDataWindow : EditorWindow
    {
        private Dictionary<string, object> cachedPreferences = new();
        private string cachedError;
        private Vector2 scrollPosition;

        [MenuItem("Tools/Jumping Joe/Clear Saved Data")]
        public static void ShowWindow()
        {
            ClearSavedDataWindow window = GetWindow<ClearSavedDataWindow>("Clear Saved Data");
            window.minSize = new Vector2(420, 320);
            window.RefreshCache();
        }

        private void OnFocus()
        {
            RefreshCache();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("JsonPrefs File", EditorStyles.boldLabel);
            string filePath = JsonPrefs.GetFilePath();
            EditorGUILayout.SelectableLabel(filePath, EditorStyles.textField,
                GUILayout.Height(EditorGUIUtility.singleLineHeight));

            bool fileExists = File.Exists(filePath);
            EditorGUILayout.LabelField(fileExists ? "Status: present" : "Status: no file (already clean)");

            using (new EditorGUI.DisabledScope(!fileExists))
            {
                if (GUILayout.Button("Reveal In Finder / Explorer"))
                {
                    EditorUtility.RevealInFinder(filePath);
                }
            }

            EditorGUILayout.Space();
            DrawStoredKeys();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Actions", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Clearing resets the difficulty draw, tutorial flags, skills and stats. " +
                "It affects this machine only -- WebGL builds keep their own browser-side copy.",
                MessageType.Info);

            if (GUILayout.Button("Clear JsonPrefs"))
            {
                if (Confirm("Clear JsonPrefs?", "Deletes preferences.json and empties the in-memory copy."))
                {
                    ClearJsonPrefs();
                }
            }

            if (GUILayout.Button("Clear PlayerPrefs"))
            {
                if (Confirm("Clear PlayerPrefs?", "Deletes every PlayerPrefs key for this project."))
                {
                    ClearPlayerPrefs();
                }
            }

            if (GUILayout.Button("Clear Both"))
            {
                if (Confirm("Clear all saved data?", "Deletes both JsonPrefs and PlayerPrefs."))
                {
                    ClearJsonPrefs();
                    ClearPlayerPrefs();
                }
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Refresh"))
            {
                RefreshCache();
            }
        }

        private void DrawStoredKeys()
        {
            EditorGUILayout.LabelField($"Stored Keys ({cachedPreferences.Count})", EditorStyles.boldLabel);

            if (!string.IsNullOrEmpty(cachedError))
            {
                EditorGUILayout.HelpBox(cachedError, MessageType.Warning);
                return;
            }

            if (cachedPreferences.Count == 0)
            {
                EditorGUILayout.LabelField("(none)");
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(140));
            foreach (KeyValuePair<string, object> entry in cachedPreferences.OrderBy(entry => entry.Key))
            {
                EditorGUILayout.LabelField(entry.Key, entry.Value == null ? "null" : entry.Value.ToString());
            }

            EditorGUILayout.EndScrollView();
        }

        private static bool Confirm(string title, string message)
        {
            return EditorUtility.DisplayDialog(title, message + "\n\nThis cannot be undone.", "Clear", "Cancel");
        }

        private void ClearJsonPrefs()
        {
            string filePath = JsonPrefs.GetFilePath();
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                // Resync the static cache, otherwise a running play session would keep serving the
                // values it loaded at startup and write them back on the next Set call.
                JsonPrefs.LoadPreferences();
                Debug.Log($"[ClearSavedData] JsonPrefs cleared ({filePath}).");
            }
            catch (Exception exception)
            {
                Debug.LogError($"[ClearSavedData] Could not clear JsonPrefs: {exception.Message}");
            }

            RefreshCache();
        }

        private void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("[ClearSavedData] PlayerPrefs cleared.");
            RefreshCache();
        }

        private void RefreshCache()
        {
            cachedPreferences = new Dictionary<string, object>();
            cachedError = null;

            string filePath = JsonPrefs.GetFilePath();
            if (!File.Exists(filePath))
            {
                Repaint();
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                // Read the file rather than the static cache: the cache is only accurate while play
                // mode is running, and it hides edits made on disk.
                cachedPreferences = JsonConvert.DeserializeObject<Dictionary<string, object>>(json)
                                    ?? new Dictionary<string, object>();
            }
            catch (Exception exception)
            {
                cachedError = $"Could not read preferences.json: {exception.Message}";
            }

            Repaint();
        }
    }
}
