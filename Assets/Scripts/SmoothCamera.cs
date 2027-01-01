using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 5f;

    private Transform targetView;
    private bool isMoving;

    void LateUpdate()
    {
        if (!isMoving || targetView == null) return;

        float newPosition = 1f - Mathf.Exp(-moveSpeed * Time.deltaTime);
        float newRotation = 1f - Mathf.Exp(-rotateSpeed * Time.deltaTime);

        transform.position = Vector3.Lerp(transform.position, targetView.position, newPosition);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetView.rotation, newRotation);

        if (Vector3.SqrMagnitude(transform.position - targetView.position) < 0.0001f &&
            Quaternion.Angle(transform.rotation, targetView.rotation) < 0.05f)
        {
            transform.position = targetView.position;
            transform.rotation = targetView.rotation;
            isMoving = false;
        }
    }

    public void MoveToView(Transform nextView)
    {
        if (nextView == null) return;
        targetView = nextView;
        isMoving = true;
    }
}