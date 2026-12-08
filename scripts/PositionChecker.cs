using UnityEngine;

/// <summary>
/// Logs transform and renderer information for debugging scene geometry.
///
/// This component is useful when configuring projection-plane corners,
/// observer positions, and other spatial references. It does not modify
/// the GameObject or any of its components.
/// </summary>
public class PositionChecker : MonoBehaviour
{
    [Header("Debug Options")]
    [Tooltip("Log the local position, world position, and scale of all parents.")]
    [SerializeField]
    private bool includeParentHierarchy = true;

    [Tooltip("Log the world-space renderer bounds when a Renderer is available.")]
    [SerializeField]
    private bool includeRendererBounds = true;

    private void Start()
    {
        LogPositionInformation();
    }

    /// <summary>
    /// Logs the requested position information.
    ///
    /// This method can also be run manually from the component's
    /// context menu in the Unity Inspector.
    /// </summary>
    [ContextMenu("Log Position Information")]
    private void LogPositionInformation()
    {
        Debug.Log(
            "PositionChecker: Object = " + gameObject.name,
            this
        );

        Debug.Log(
            "PositionChecker: Local Position = " + transform.localPosition +
            " | World Position = " + transform.position,
            this
        );

        if (includeParentHierarchy)
        {
            LogParentHierarchy();
        }

        if (includeRendererBounds)
        {
            LogRendererBounds();
        }
    }

    /// <summary>
    /// Logs the transform hierarchy above this GameObject.
    /// </summary>
    private void LogParentHierarchy()
    {
        Transform parent = transform.parent;
        int hierarchyLevel = 1;

        while (parent != null)
        {
            Debug.Log(
                "PositionChecker: Parent " + hierarchyLevel +
                " = " + parent.name +
                " | Local Position = " + parent.localPosition +
                " | World Position = " + parent.position +
                " | Lossy Scale = " + parent.lossyScale,
                this
            );

            parent = parent.parent;
            hierarchyLevel++;
        }
    }

    /// <summary>
    /// Logs world-space renderer bounds if this GameObject has a Renderer.
    /// </summary>
    private void LogRendererBounds()
    {
        Renderer attachedRenderer = GetComponent<Renderer>();

        if (attachedRenderer == null)
        {
            Debug.Log(
                "PositionChecker: No Renderer is attached to " +
                gameObject.name + ".",
                this
            );
            return;
        }

        Debug.Log(
            "PositionChecker: Renderer Bounds Center = " +
            attachedRenderer.bounds.center +
            " | Renderer Bounds Size = " +
            attachedRenderer.bounds.size,
            this
        );
    }
}
