using UnityEngine;
using UnityEngine.UIElements;

public class Elevator : MonoBehaviour
{
    [SerializeField] private Transform[] cpElArr;
    [SerializeField] private float _speed = 2f;

    private bool isMoving;
    private int currentPosition;

    private void Update()
    {
        if (!isMoving) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            cpElArr[currentPosition].position,
            _speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, cpElArr[currentPosition].position) < 0.05f)
        {
            currentPosition++;

            if (currentPosition >= cpElArr.Length)
            {
                currentPosition = 0;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isMoving = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isMoving = false;
        }
    }
}
