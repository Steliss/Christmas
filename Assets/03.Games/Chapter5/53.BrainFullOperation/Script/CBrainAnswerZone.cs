using UnityEngine;

public class CBrainAnswerZone : MonoBehaviour
{
    [SerializeField] private EBrainAnswer _answer;

    public EBrainAnswer Answer => _answer;
}