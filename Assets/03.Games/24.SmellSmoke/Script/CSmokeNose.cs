using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class CSmellNose : MonoBehaviour
{
    public event Action Smelled;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!isActiveAndEnabled || !col.TryGetComponent(out CSmoke smoke))
        {
            Debug.Log($"col : {col}");
            return;
        }

        smoke.Despawn();
        Smelled?.Invoke();
    }
}