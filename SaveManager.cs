using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour {
    public static SaveManager Instance { get; private set; }

    [SerializeField] private bool isCryptoEnabled;

    private string SavePath => Application.persistentDataPath + "/Saves";
    private string saveExtension;

    private float autoSaveIntervalInSeconds = 15f;
    private float timerAutoSave;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one SaveManager Instance");
        }

        Instance = this;
    }

    void Start() {
        saveExtension = isCryptoEnabled ? ".save" : ".json";
    }

    void Update() {
        timerAutoSave = Time.deltaTime;

        if (timerAutoSave >= autoSaveIntervalInSeconds) {
            SaveGame();
            timerAutoSave--;
        }
    }

    public string[] GetAllSaveFiles() {
        if (!Directory.Exists(SavePath)) {
            Directory.CreateDirectory(SavePath);
        }

        return Directory.GetFiles(SavePath, $"*{saveExtension}");
    }

    public void SaveGame() {
        SaveGame("OrnitoRico_Save01");
    }

    public void SaveGame(string slotName) {
        GameData gameData = GameManager.Instance.gameData;

        gameData.saveTime = DateUtil.DateTimeToString(DateTime.UtcNow);

        string json = JsonUtility.ToJson(gameData, true);

        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            PlayerPrefs.SetString(slotName, json);
            PlayerPrefs.Save();
        } else {
            if (!Directory.Exists(SavePath))
                Directory.CreateDirectory(SavePath);

            string path = Path.Combine(SavePath, $"{slotName}{saveExtension}");

            if (isCryptoEnabled) {
                File.WriteAllText(path, CryptoUtils.Encrypt(json));
            } else {
                File.WriteAllText(path, json);
            }
        }

        Debug.Log($"[Save] Save '{slotName}' completed.");
    }

    public void LoadGame() {
        LoadGame("OrnitoRico_Save01");
    }

    public void LoadGame(string slotName) {
        string json = null;

        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            if (!PlayerPrefs.HasKey(slotName)) {
                Debug.LogWarning($"[SaveManager] Save '{slotName}' not found in WebGl");
                return;
            }
            json = PlayerPrefs.GetString(slotName);
        } else {
            string path = Path.Combine(SavePath, $"{slotName}{saveExtension}");

            if (!File.Exists(path)) {
                Debug.LogWarning($"[SaveManager] Save '{slotName}' not found in path '{path}'");
                return;
            }

            if (isCryptoEnabled) {
                json = CryptoUtils.Decrypt(File.ReadAllText(path));
            } else {
                json = File.ReadAllText(path);
            }
        }

        GameManager.Instance.gameData = JsonUtility.FromJson<GameData>(json);

        Debug.Log($"[Load] Load '{slotName}' completed.");
    }

    public bool SaveExists(string slotName) {
        return File.Exists(Path.Combine(SavePath, $"{slotName}{saveExtension}"));
    }

    public void DeleteSave(string slotName) {
        string path = Path.Combine(SavePath, $"{slotName}{saveExtension}");
        if (File.Exists(path)) {
            File.Delete(path);
            Debug.Log($"[SaveManager] Slot '{slotName}' deleted.");
        }
    }

    private void OnApplicationQuit() {
        if (GameManager.Instance.State != GameManager.GameState.WaitingToStart)
            SaveGame();
    }

    private void OnApplicationPause(bool pause) {
        if (pause && GameManager.Instance.State != GameManager.GameState.WaitingToStart) {
            SaveGame();
        }
    }
}
