using UnityEngine;

/// <summary>
/// Controls the circular bounce marker on the pitch.
/// WASD moves it; position is fed to BallLauncher before bowling.
/// </summary>
public class BounceMarker : MonoBehaviour
{
    [Header("Marker")]
    [SerializeField] private Transform markerTransform;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Pitch Bounds (world X / Z)")]
    [SerializeField] private float minZ = 5f;
    [SerializeField] private float maxZ = 16f;
    [SerializeField] private float minX = -1.5f;
    [SerializeField] private float maxX = 1.5f;

    [Header("Ground Y")]
    [SerializeField] private float groundY = 0f;

    [Header("References")]
    [SerializeField] private BallLauncher ballLauncher;

    private Vector3 defaultPosition;
    private bool isControllable = true;

    private void Awake()
    {
        if (markerTransform == null)
            markerTransform = transform;

        defaultPosition = markerTransform.position;

        // Tell BallLauncher where to read the bounce position from
        ballLauncher?.SetBounceMarkerTransform(markerTransform);
    }

    private void Update()
    {
        if(isControllable) HandleInput();
    }

    public void ResetMarker()
    {
        markerTransform.position = defaultPosition;
        ShowMarker();
    }

    public void ShowMarker()
    {
        isControllable = true;
    }

    public void HideMarker()
    {
        isControllable = false;
    }

    private void HandleInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        // WASD or Arrow keys
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical = -1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;

        if (horizontal == 0f && vertical == 0f) return;

        Vector3 pos = markerTransform.position;
        pos.x += horizontal * moveSpeed * Time.deltaTime;
        pos.z += vertical * moveSpeed * Time.deltaTime;
        pos.y = groundY;

        // Clamp within pitch bounds
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

        markerTransform.position = pos;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
        Vector3 center = new Vector3((minX + maxX) * 0.5f, groundY, (minZ + maxZ) * 0.5f);
        Vector3 size = new Vector3(maxX - minX, 0.05f, maxZ - minZ);
        Gizmos.DrawCube(center, size);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, size);
    }
}