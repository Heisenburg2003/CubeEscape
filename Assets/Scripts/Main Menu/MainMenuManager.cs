using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
   public GameObject MainMenuPanel;
   public GameObject SoundSettingPanel;
   public GameObject SelectLevelPanel;

public void OpenSettings()
{
   MainMenuPanel.SetActive(false);
   SelectLevelPanel.SetActive(false);
   SoundSettingPanel.SetActive(true);
}

public void SelectLevels()
{
   MainMenuPanel.SetActive(false);
   SelectLevelPanel.SetActive(true);
   SoundSettingPanel.SetActive(false);
}

public void CloseOpenSettings()
{
   MainMenuPanel.SetActive(true);
   SelectLevelPanel.SetActive(false);
   SoundSettingPanel.SetActive(false);
}

public void CloseSelectLevels()
{
   MainMenuPanel.SetActive(true);
   SelectLevelPanel.SetActive(false);
   SoundSettingPanel.SetActive(false);
}


 public void LoadScene(string sceneName)
 {
    SceneManager.LoadScene(sceneName);

 }

 public void QuitGame()
 {
    Application.Quit();
 }
}
