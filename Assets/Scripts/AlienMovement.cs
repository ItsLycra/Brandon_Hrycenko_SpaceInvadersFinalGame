
using UnityEngine;

public class AlienMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float horizontalLimit = 7f;
    public float dropDistance = 0.5f;

    private int direction = 1;

    void Update()
    {
        float currentSpeed = moveSpeed;

        if (GameController.Instance != null &&
            GameController.Instance.CurrentLevel == 2)
        {
            currentSpeed *= 1.5f;
        }

        transform.position += Vector3.right * direction * currentSpeed * Time.deltaTime;

        if (transform.position.x >= horizontalLimit && direction == 1)
        {
            direction = -1;
            MoveDown();
        }
        else if (transform.position.x <= -horizontalLimit && direction == -1)
        {
            direction = 1;
            MoveDown();
        }
    }

    void MoveDown()
    {
        transform.position += Vector3.down * dropDistance;
    }
}
