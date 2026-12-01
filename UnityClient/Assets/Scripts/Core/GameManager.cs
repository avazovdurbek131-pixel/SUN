using System;
using UnityEngine;
using MinecraftUltimate.World;
using MinecraftUltimate.Networking;
using MinecraftUltimate.UI;

namespace MinecraftUltimate.Core
{
    public enum GameMode { Survival, Creative, Hardcore, Adventure, Multiplayer, PvPArena, ZombieSurvival, StoryMode }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameMode CurrentGameMode = GameMode.Survival;
        public int WorldSeed = 20261201;
        public bool IsPaused = false;
        public float GameTimeHours = 8.0f;
        public float DayDurationSeconds = 1200f;

        public WorldGenerator WorldGen;
        public NetworkClientManager NetClient;
        public UIManager UI;
        public WeatherSystem Weather;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Application.targetFrameRate = 144;
            UI?.ShowMainMenu();
        }

        private void Update()
        {
            if (!IsPaused)
            {
                GameTimeHours += (24f / DayDurationSeconds) * Time.deltaTime;
                if (GameTimeHours >= 24f) GameTimeHours -= 24f;
                if (CurrentGameMode == GameMode.ZombieSurvival && (GameTimeHours >= 20f || GameTimeHours <= 5f) && Time.frameCount % 300 == 0)
                    WorldGen?.SpawnHostileWave(8);
            }
            if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        }

        public void StartNewGame(GameMode mode, int seed, string serverAddress = "")
        {
            CurrentGameMode = mode;
            WorldSeed = seed == 0 ? UnityEngine.Random.Range(100000, 999999) : seed;
            UI?.ShowLoadingScreen("Generating Procedural 3D World...");
            WorldGen?.InitializeWorld(WorldSeed, mode);
            if (mode == GameMode.Multiplayer || mode == GameMode.PvPArena || !string.IsNullOrEmpty(serverAddress))
                NetClient?.ConnectToServer(string.IsNullOrEmpty(serverAddress) ? "ws://localhost:8080" : serverAddress, mode.ToString());
            UI?.ShowGameplayHUD();
            IsPaused = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = (CurrentGameMode == GameMode.Multiplayer || CurrentGameMode == GameMode.PvPArena) ? 1f : (IsPaused ? 0f : 1f);
            Cursor.lockState = IsPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = IsPaused;
            UI?.SetPauseMenu(IsPaused);
        }
    }
}
