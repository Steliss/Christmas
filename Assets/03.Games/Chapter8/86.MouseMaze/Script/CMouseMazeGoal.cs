using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class CMouseMazeGoal : MonoBehaviour
{
    public event Action OnReachGoal;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<CMouseMazeMouse>(out _))
        {
            OnReachGoal?.Invoke();
        }
    }
}
