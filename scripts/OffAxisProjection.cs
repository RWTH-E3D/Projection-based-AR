using UnityEngine;

/// <summary>
/// Applies an off-axis perspective projection to the attached camera.
///
/// The projection plane is defined by its lower-left, lower-right, and
/// upper-left corners. The camera shares the observer's eye position and
/// uses an asymmetric viewing frustum derived from the plane geometry.
///
/// Camera rotation and target-display assignment must be configured
/// separately. This script updates only the camera position and projection
/// matrix.
/// </summary>
[RequireComponent(typeof(Camera))]
public class OffAxisProjection : MonoBehaviour
{
    [Header("Projection Plane")]
    [Tooltip("Lower-left corner of the projection plane: p_LL.")]
    public Transform pa;

    [Tooltip("Lower-right corner of the projection plane: p_LR.")]
    public Transform pb;

    [Tooltip("Upper-left corner of the projection plane: p_UL.")]
    public Transform pc;

    [Header("Observer")]
    [Tooltip("Observer eye position shared by all projection cameras.")]
    public Transform eye;

    // Prevents invalid projection calculations when the observer is
    // extremely close to the projection plane.
    private const float MinimumEyeDistance = 0.01f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (!HasRequiredReferences())
        {
            return;
        }

        Vector3 eyePosition = eye.position;
        Vector3 lowerLeft = pa.position;
        Vector3 lowerRight = pb.position;
        Vector3 upperLeft = pc.position;

        // Keep the camera at the observer's eye position.
        // Camera rotation is intentionally left unchanged.
        transform.position = eyePosition;

        // Vectors from the observer to the projection-plane corners.
        Vector3 toLowerLeft = lowerLeft - eyePosition;
        Vector3 toLowerRight = lowerRight - eyePosition;
        Vector3 toUpperLeft = upperLeft - eyePosition;

        // Construct the local coordinate system of the projection plane.
        Vector3 right = (lowerRight - lowerLeft).normalized;
        Vector3 up = (upperLeft - lowerLeft).normalized;
        Vector3 normal = Vector3.Cross(right, up).normalized;

        // Ensure that the plane normal points toward the observer.
        if (Vector3.Dot(normal, eyePosition - lowerLeft) < 0f)
        {
            normal = -normal;
        }

        // Perpendicular distance from the observer to the projection plane.
        float eyeToPlaneDistance = -Vector3.Dot(toLowerLeft, normal);

        if (eyeToPlaneDistance <= MinimumEyeDistance)
        {
            return;
        }

        float nearClip = cam.nearClipPlane;
        float farClip = cam.farClipPlane;

        // Project the physical plane boundaries onto the near clipping plane.
        // These signed boundaries define the asymmetric viewing frustum.
        float left =
            Vector3.Dot(right, toLowerLeft) *
            nearClip / eyeToPlaneDistance;

        float rightBoundary =
            Vector3.Dot(right, toLowerRight) *
            nearClip / eyeToPlaneDistance;

        float bottom =
            Vector3.Dot(up, toLowerLeft) *
            nearClip / eyeToPlaneDistance;

        float top =
            Vector3.Dot(up, toUpperLeft) *
            nearClip / eyeToPlaneDistance;

        cam.projectionMatrix = CreateOffAxisProjectionMatrix(
            left,
            rightBoundary,
            bottom,
            top,
            nearClip,
            farClip
        );
    }

    /// <summary>
    /// Checks whether all required scene references have been assigned.
    /// </summary>
    private bool HasRequiredReferences()
    {
        return pa != null &&
               pb != null &&
               pc != null &&
               eye != null;
    }

    /// <summary>
    /// Creates a perspective projection matrix for an asymmetric frustum.
    ///
    /// l, r, b, and t are the signed left, right, bottom, and top boundaries
    /// on the near clipping plane. n and f are the near and far clipping
    /// distances.
    /// </summary>
    private static Matrix4x4 CreateOffAxisProjectionMatrix(
        float l,
        float r,
        float b,
        float t,
        float n,
        float f)
    {
        Matrix4x4 matrix = new Matrix4x4();

        matrix[0, 0] = 2f * n / (r - l);
        matrix[0, 1] = 0f;
        matrix[0, 2] = (r + l) / (r - l);
        matrix[0, 3] = 0f;

        matrix[1, 0] = 0f;
        matrix[1, 1] = 2f * n / (t - b);
        matrix[1, 2] = (t + b) / (t - b);
        matrix[1, 3] = 0f;

        matrix[2, 0] = 0f;
        matrix[2, 1] = 0f;
        matrix[2, 2] = -(f + n) / (f - n);
        matrix[2, 3] = -(2f * f * n) / (f - n);

        matrix[3, 0] = 0f;
        matrix[3, 1] = 0f;
        matrix[3, 2] = -1f;
        matrix[3, 3] = 0f;

        return matrix;
    }
}
