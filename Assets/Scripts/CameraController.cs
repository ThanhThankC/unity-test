using System;
using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform playerTarget;

    [Header("Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 10f, -5f);
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float goalReachDistance = 2f;
    [SerializeField] private float returnDelay = 2f;
    [SerializeField] private float timeout = 10f;

    private Transform currentTarget;
    private Coroutine returnCoroutine;

    private void Start()
    {
        currentTarget = playerTarget;
    }

    public void FollowBall(Transform ball, Transform goalTarget, Action onReturnToPlayer = null)
    {
        if (returnCoroutine != null)
            StopCoroutine(returnCoroutine);

        currentTarget = ball;
        returnCoroutine = StartCoroutine(ReturnToPlayerAfterGoal(ball, goalTarget, onReturnToPlayer));
    }

    private IEnumerator ReturnToPlayerAfterGoal(Transform ball, Transform goalTarget, Action onReturnToPlayer = null)
    {
        float elapsed = 0f;
        while (ball != null)
        {
            elapsed += Time.deltaTime;
            if (elapsed > timeout) break;

            float dist = Vector3.Distance(ball.position, goalTarget.position);
            if (dist < goalReachDistance) break;

            yield return null;
        }

        yield return new WaitForSeconds(returnDelay);

        onReturnToPlayer?.Invoke();
        currentTarget = playerTarget;
        returnCoroutine = null;
    }

    private void LateUpdate()
    {
        if (currentTarget == null) return;

        Vector3 followPosition = currentTarget.position + offset;
        transform.position = Vector3.Lerp(transform.position, followPosition, smoothSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(60f, 0f, 0f);
    }
}
