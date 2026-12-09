using System.Collections.Generic;
using UnityEngine;

public class CSnackPlacer : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private List<Transform> _transforms;
    [SerializeField] private List<GameObject> _gameObjects;

    #endregion


    private void OnEnable()
    {
        ShufflePlacement();
    }


    private void ShufflePlacement()
    {
        if (_transforms.Count != _gameObjects.Count)
        {
            Debug.LogError("[CSnackPlacer] 위치와 물건 개수 불일치");
            return;
        }

        for (int i = 0; i < _transforms.Count; i++)
        {
            int randomIndex = Random.Range(i, _transforms.Count);

            Transform temp = _transforms[i];
            _transforms[i] = _transforms[randomIndex];
            _transforms[randomIndex] = temp;

            _gameObjects[i].transform.position = _transforms[i].position;
        }
    }
}