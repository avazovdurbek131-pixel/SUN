using UnityEngine;

namespace MinecraftUltimate.UI
{
    public class UIManager : MonoBehaviour
    {
        public GameObject MainMenuPanel, GameplayHUDPanel, PauseMenuPanel, LoadingScreenPanel;
        public void ShowMainMenu() { HideAll(); if (MainMenuPanel) MainMenuPanel.SetActive(true); }
        public void ShowLoadingScreen(string msg) { HideAll(); if (LoadingScreenPanel) LoadingScreenPanel.SetActive(true); }
        public void ShowGameplayHUD() { HideAll(); if (GameplayHUDPanel) GameplayHUDPanel.SetActive(true); }
        public void SetPauseMenu(bool active) { if (PauseMenuPanel) PauseMenuPanel.SetActive(active); }
        private void HideAll() { if (MainMenuPanel) MainMenuPanel.SetActive(false); if (GameplayHUDPanel) GameplayHUDPanel.SetActive(false); if (PauseMenuPanel) PauseMenuPanel.SetActive(false); if (LoadingScreenPanel) LoadingScreenPanel.SetActive(false); }
    }
}
