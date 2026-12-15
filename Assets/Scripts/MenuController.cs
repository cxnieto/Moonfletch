using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Main";

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (GetComponent<MenuScreens>() == null)
            gameObject.AddComponent<MenuScreens>().Init(this);
    }

    public void PlayGame()
    {
        PlayStage(Mathf.Min(Progress.Unlocked, StageSession.Count - 1));
    }

    public void PlayStage(int index)
    {
        StageSession.Index = index;
        GameSettings.Save();
        SceneFlow.Load(gameSceneName);
    }

    public void QuitGame()
    {
        GameSettings.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
