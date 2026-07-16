using System.Collections.Generic;
using UnityEngine;

public class KickManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject kickButton;
    [SerializeField] private GameObject autoKickButton;
    [SerializeField] private PlayerDetector player;
    [SerializeField] private LayerMask ballLayer;
    [SerializeField] private Transform[] goals;
    [SerializeField] private Transform[] balls;
    [SerializeField] private CameraController cameraController;

    [Header("Settings")]
    [SerializeField] private float kickForce = 10f;
    [SerializeField][Range(0f, 90f)] private float loftAngle = 20f;

    private bool isCameraFollowing;

    private void Awake()
    {
        player.OnBallNearbyChanged += ToggleKickButton;
    }

    private void OnDestroy()
    {
        player.OnBallNearbyChanged -= ToggleKickButton;
    }

    public void OnKickButtonPressed()
    {
        if (!kickButton.activeSelf) return;

        var nearestBall = GetNearestBall();
        if (nearestBall == null) return;

        KickBallToGoal(nearestBall);
    }

    public void OnAutoKickButtonPressed()
    {
        Transform farthestBall = null;
        float maxDist = -1;

        if (balls == null || balls.Length <= 0) return;
        foreach (var ball in balls)
        {
            float dist = Vector3.Distance(player.transform.position, ball.position);
            if (dist > maxDist)
            {
                maxDist = dist;
                farthestBall = ball;
            }
        }
        if (farthestBall == null) return;
        KickBallToGoal(farthestBall);
    }

    private void KickBallToGoal(Transform ball)
    {
        var nearestGoal = GetNearestGoal(ball.position);

        Vector3 flatDirection = (nearestGoal.position - ball.position);

        flatDirection.y = 0;
        flatDirection = flatDirection.normalized;

        float loftRad = loftAngle * Mathf.Deg2Rad;
        Vector3 direction = flatDirection * Mathf.Cos(loftRad) + Vector3.up * Mathf.Sin(loftRad);

        var ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null) return;
        ballRb.AddForce(direction * kickForce, ForceMode.Impulse);

        ToggleButton(kickButton, false);
        ToggleButton(autoKickButton, false);
        isCameraFollowing = true;

        cameraController.FollowBall(ball, nearestGoal,
            () =>
            {
                ToggleButton(kickButton, player.BallsInRange.Count > 0);
                ToggleButton(autoKickButton, true);
                isCameraFollowing = false;
            });
    }

    private Transform GetNearestBall() => GetNearest(player.transform.position, player.BallsInRange); 

    private Transform GetNearestGoal(Vector3 ballPos) => GetNearest(ballPos, goals); 

    private Transform GetNearest(Vector3 centerPos, IEnumerable<Transform> targets)
    {
        Transform nearest = null;
        float minDist = float.MaxValue;

        if (targets == null) return null;
        foreach (var t in targets)
        {
            float dist = Vector3.Distance(centerPos, t.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = t;
            }
        }
        return nearest;
    }

    private void ToggleKickButton(bool isNear) => ToggleButton(kickButton, isNear && !isCameraFollowing);

    private void ToggleButton(GameObject button, bool isActivate)
    {
        if (button.activeSelf != isActivate)
            button.SetActive(isActivate);
    }
}
