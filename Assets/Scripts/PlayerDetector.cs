using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PlayerDetector : MonoBehaviour
{
    [SerializeField] private string ballTag = "Ball";

    public event Action<bool> OnBallNearbyChanged;

    private HashSet<Transform> ballsInRange = new();

    public IReadOnlyCollection<Transform> BallsInRange => ballsInRange;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(ballTag)) return;

        ballsInRange.Add(other.GetComponent<Transform>());
        OnBallNearbyChanged?.Invoke(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(ballTag)) return;

        ballsInRange.Remove(other.GetComponent<Transform>());
        if (ballsInRange.Count == 0)
            OnBallNearbyChanged?.Invoke(false);
    }
}
