using UnityEngine;

/// <summary>
/// Activates the configured Unity displays for a multi-display setup.
///
/// Attach this component to one active GameObject in the scene. Display
/// activation is performed only once, even if multiple instances exist.
///
/// This script does not assign cameras to displays. Configure each camera's
/// Target Display property separately in the Unity Inspector.
/// </summary>
public class MultiDisplay : MonoBehaviour
{
    [Header("Display Activation")]
    [Tooltip(
        "Zero-based display indices. The default indices 1, 2, and 3 " +
        "correspond to Display 2, Display 3, and Display 4 in Unity."
    )]
    [SerializeField]
    private int[] displayIndices = { 1, 2, 3 };

    // Prevents repeated activation when the component exists in multiple
    // scenes or on multiple GameObjects.
    private static bool displaysActivated = false;

    private void Start()
    {
        if (displaysActivated)
        {
            return;
        }

        displaysActivated = true;

        int connectedDisplayCount = Display.displays.Length;
        Debug.Log("Connected displays: " + connectedDisplayCount);

        if (displayIndices == null || displayIndices.Length == 0)
        {
            Debug.LogWarning(
                "MultiDisplay: No display indices have been configured."
            );
            return;
        }

        foreach (int displayIndex in displayIndices)
        {
            ActivateDisplay(displayIndex, connectedDisplayCount);
        }
    }

    /// <summary>
    /// Activates a display if its index is valid and the display is available.
    /// </summary>
    private void ActivateDisplay(
        int displayIndex,
        int connectedDisplayCount)
    {
        if (displayIndex < 0)
        {
            Debug.LogWarning(
                "MultiDisplay: Display indices cannot be negative. " +
                "Invalid index: " + displayIndex
            );
            return;
        }

        if (displayIndex >= connectedDisplayCount)
        {
            Debug.LogWarning(
                "MultiDisplay: Display " + displayIndex +
                " is not available. Connected displays: " +
                connectedDisplayCount
            );
            return;
        }

        Display.displays[displayIndex].Activate();

        Debug.Log(
            "MultiDisplay: Activated display " + displayIndex + "."
        );
    }
}
