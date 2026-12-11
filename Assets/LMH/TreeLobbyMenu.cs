using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TreeLobbyMenu : MonoBehaviour
{
    public void StartNextChapter()
    {
        SceneManager.LoadScene("GameScene");
    }
}
