using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneBgm : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private void Start()
    {
        AudioManager.Instance?.PlayBgm(clip);
    }
}
