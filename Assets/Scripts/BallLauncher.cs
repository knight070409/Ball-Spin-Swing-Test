using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball & Positions")]
    [SerializeField] private Transform ball;
    [SerializeField] private Transform bowlerSpawnLeft;
    [SerializeField] private Transform bowlerSpawnRight;
    [SerializeField] private Transform bounceMarkerTransform;

    [Header("Ball Speed")]
    [SerializeField] private float ballSpeed = 8f;
    [SerializeField] private float ballHeight = 3f;

    [Header("Bounce Physics")]
    [Range(0f, 3f)]
    [SerializeField] private float bounciness = 0.6f;

    [Header("Swing Settings")]
    [SerializeField] private float maxSwingStrength = 5f;

    [Header("Spin Settings")]
    [SerializeField] private float maxSpinAngle = 35f;

    [Header("Ground")]
    [SerializeField] private float groundY = 0f;

    [Header("Debug Gizmos")]
    [SerializeField] private bool showSwingPath = true;
    [SerializeField] private bool showSpinPath = true;
    [SerializeField] private bool showPostBouncePath = true;
    [SerializeField] private int gizmoResolution = 30;

    private BowlingManager.BowlingMode mode;
    private BowlingManager.BowlingSide side;
    private float strength;

    private Vector3 startPos;
    private Vector3 bouncePos;
    private Vector3 postBounceDirection;

    private Coroutine bowlingCoroutine;

    // Gizmo data
    private List<Vector3> airPathPoints = new List<Vector3>();
    private List<Vector3> postBouncePoints = new List<Vector3>();
    private bool gizmoDataReady = false;

    private void Awake()
    {
        if (ball != null)
            ball.gameObject.SetActive(false);
    }

    public void LaunchBall(BowlingManager.BowlingMode mode, BowlingManager.BowlingSide side, float strength)
    {
        this.mode = mode;
        this.side = side;
        this.strength = strength;

        startPos = (side == BowlingManager.BowlingSide.Left)
            ? bowlerSpawnLeft.position
            : bowlerSpawnRight.position;

        bouncePos = bounceMarkerTransform.position;

        ball.position = startPos;
        ball.gameObject.SetActive(true);

        // build gizmo preview before bowling
        BuildGizmoPath();

        if (bowlingCoroutine != null)
            StopCoroutine(bowlingCoroutine);

        bowlingCoroutine = StartCoroutine(
            mode == BowlingManager.BowlingMode.Swing ? BowlSwing() : BowlSpin()
        );
    }

    public void ResetBall()
    {
        if (bowlingCoroutine != null)
        {
            StopCoroutine(bowlingCoroutine);
            bowlingCoroutine = null;
        }

        if (ball != null)
            ball.gameObject.SetActive(false);
    }

    public void SetBounceMarkerTransform(Transform marker)
    {
        bounceMarkerTransform = marker;
    }

    // SWING
    private IEnumerator BowlSwing()
    {
        Vector3 forwardDir = (bouncePos - startPos).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forwardDir);

        float totalDist = Vector3.Distance(startPos, bouncePos);
        float travelled = 0f;

        float swingSign = (side == BowlingManager.BowlingSide.Left) ? -1f : 1f;

        Vector3 prevPos = ball.position;

        while (travelled < totalDist)
        {
            float step = ballSpeed * Time.deltaTime;
            travelled += step;

            float t = Mathf.Clamp01(travelled / totalDist);

            Vector3 basePos = Vector3.Lerp(startPos, bouncePos, t);
            float curve = swingSign * maxSwingStrength * strength * (t * (1f - t)) * 4f;
            Vector3 pos = basePos + right * curve;
            pos.y = groundY + Mathf.Sin(t * Mathf.PI) * ballHeight;

            prevPos = ball.position;
            ball.position = pos;

            yield return null;
        }

        Vector3 lastCurvePos = ball.position;
        ball.position = new Vector3(bouncePos.x, groundY + 0.05f, bouncePos.z);

        Vector3 dir = (lastCurvePos - prevPos).normalized;
        dir.y = 0f;
        postBounceDirection = dir.normalized;

        yield return MovePostBounce();
        FinishBall();
    }

    // SPIN
    private IEnumerator BowlSpin()
    {
        Vector3 forwardDir = (bouncePos - startPos).normalized;

        float totalDist = Vector3.Distance(startPos, bouncePos);
        float travelled = 0f;

        while (travelled < totalDist)
        {
            float step = ballSpeed * Time.deltaTime;
            travelled += step;

            float t = Mathf.Clamp01(travelled / totalDist);

            Vector3 pos = Vector3.Lerp(startPos, bouncePos, t);
            pos.y = groundY + Mathf.Sin(t * Mathf.PI) * ballHeight;

            ball.position = pos;
            yield return null;
        }

        ball.position = new Vector3(bouncePos.x, groundY + 0.05f, bouncePos.z);

        float spinSign = (side == BowlingManager.BowlingSide.Left) ? 1f : -1f;
        float spinAngle = maxSpinAngle * strength * spinSign;

        Vector3 newDir = Quaternion.Euler(0f, spinAngle, 0f) * forwardDir;
        newDir.y = 0f;
        postBounceDirection = newDir.normalized;

        yield return MovePostBounce();
        FinishBall();
    }

    // POST BOUNCE
    private IEnumerator MovePostBounce()
    {
        float totalDistance = 15f;
        float travelled = 0f;
        Vector3 pos = ball.position;

        float currentSpeed = ballSpeed;
        float currentHeight = bounciness * strength;
        float bounceStride = 15f;
        float heightDecay = 0.5f;
        float speedDecay = 0.95f;
        float minHeight = 0.05f;

        while (travelled < totalDistance)
        {
            if (currentHeight < minHeight)
            {
                while (travelled < totalDistance)
                {
                    float step = currentSpeed * Time.deltaTime;
                    travelled += step;
                    pos += postBounceDirection * step;
                    pos.y = groundY + 0.05f;
                    ball.position = pos;
                    yield return null;
                }
                break;
            }

            float bounceStart = travelled;
            float bounceEnd = Mathf.Min(bounceStart + bounceStride, totalDistance);

            while (travelled < bounceEnd)
            {
                float step = currentSpeed * Time.deltaTime;
                travelled += step;
                pos += postBounceDirection * step;

                float t = (travelled - bounceStart) / bounceStride;
                t = Mathf.Clamp01(t);

                pos.y = groundY + Mathf.Sin(t * Mathf.PI) * currentHeight;

                ball.position = pos;
                yield return null;
            }

            currentHeight *= heightDecay;
            currentSpeed *= speedDecay;
            bounceStride *= 0.7f;
            bounceStride = Mathf.Max(bounceStride, 0.5f);
        }
    }

    private void FinishBall()
    {
        Debug.Log("Ball finished moving after bounce.");
        BowlingManager.Instance?.OnBallComplete();
    }

    // builds gizmo lines in scene view matching exact ball path
    private void BuildGizmoPath()
    {
        airPathPoints.Clear();
        postBouncePoints.Clear();
        gizmoDataReady = false;

        if (bounceMarkerTransform == null) return;

        Vector3 sPos = (side == BowlingManager.BowlingSide.Left)
            ? bowlerSpawnLeft.position
            : bowlerSpawnRight.position;

        Vector3 bPos = bounceMarkerTransform.position;
        Vector3 forwardDir = (bPos - sPos).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forwardDir);
        float swingSign = (side == BowlingManager.BowlingSide.Left) ? -1f : 1f;

        // AIR PATH
        for (int i = 0; i <= gizmoResolution; i++)
        {
            float t = (float)i / gizmoResolution;
            Vector3 basePos = Vector3.Lerp(sPos, bPos, t);

            if (mode == BowlingManager.BowlingMode.Swing)
            {
                float curve = swingSign * maxSwingStrength * strength * (t * (1 - t)) * 4f;
                basePos += right * curve;
            }

            basePos.y = groundY + Mathf.Sin(t * Mathf.PI) * ballHeight;
            airPathPoints.Add(basePos);
        }

        // POST BOUNCE PATH - straight line in postBounceDirection
        // estimate direction same way BowlSwing does
        Vector3 preLastPos = airPathPoints.Count >= 2
            ? airPathPoints[airPathPoints.Count - 2]
            : sPos;
        Vector3 lastAirPos = airPathPoints.Count >= 1
            ? airPathPoints[airPathPoints.Count - 1]
            : bPos;

        Vector3 estimatedDir;

        if (mode == BowlingManager.BowlingMode.Swing)
        {
            estimatedDir = (lastAirPos - preLastPos).normalized;
            estimatedDir.y = 0f;
        }
        else
        {
            // spin - direction changes at bounce
            float spinSign = (side == BowlingManager.BowlingSide.Left) ? 1f : -1f;
            float spinAngle = maxSpinAngle * strength * spinSign;
            estimatedDir = Quaternion.Euler(0f, spinAngle, 0f) * forwardDir;
            estimatedDir.y = 0f;
        }

        estimatedDir = estimatedDir.normalized;

        Vector3 postStart = new Vector3(bPos.x, groundY + 0.05f, bPos.z);
        for (int i = 0; i <= gizmoResolution; i++)
        {
            float d = (15f / gizmoResolution) * i;
            postBouncePoints.Add(postStart + estimatedDir * d);
        }

        gizmoDataReady = true;
    }

    private void OnDrawGizmos()
    {
        if (!gizmoDataReady) return;

        // AIR PATH
        if (showSwingPath && mode == BowlingManager.BowlingMode.Swing && airPathPoints.Count > 1)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < airPathPoints.Count - 1; i++)
                Gizmos.DrawLine(airPathPoints[i], airPathPoints[i + 1]);

            // bounce point marker
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(bouncePos, 0.15f);
        }

        if (showSpinPath && mode == BowlingManager.BowlingMode.Spin && airPathPoints.Count > 1)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < airPathPoints.Count - 1; i++)
                Gizmos.DrawLine(airPathPoints[i], airPathPoints[i + 1]);

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(bouncePos, 0.15f);
        }

        // POST BOUNCE PATH
        if (showPostBouncePath && postBouncePoints.Count > 1)
        {
            // red for swing post bounce, magenta for spin post bounce
            Gizmos.color = mode == BowlingManager.BowlingMode.Swing
                ? Color.red
                : Color.magenta;

            for (int i = 0; i < postBouncePoints.Count - 1; i++)
                Gizmos.DrawLine(postBouncePoints[i], postBouncePoints[i + 1]);

            // arrow at end showing direction
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(postBouncePoints[postBouncePoints.Count - 1], 0.1f);
        }
    }
}