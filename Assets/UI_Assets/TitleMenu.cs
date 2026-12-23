using UnityEngine;

public class TitleMenu : MonoBehaviour
{
    public void OpenFreeMode()
    {
        CFreeModeSession.OpenMenu();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
