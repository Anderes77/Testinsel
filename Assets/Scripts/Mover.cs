using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool faceTarget = true;

    private Vector3 targetPosition;
    private bool isMoving;

    public void MoveTo(Vector3 position)
    {
        targetPosition = position;
        isMoving = true;

        if (faceTarget)
        {
            transform.LookAt(targetPosition);
        }
    }

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        isMoving = transform.position != targetPosition;
    }
}