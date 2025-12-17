using UnityEngine;
namespace JamesMLAgents
{
    public class MovingPlatform : MonoBehaviour
    {
        public Transform startingPoint;
        public Transform finishingPoint;

        public float moveSpeed = 5f;

        // Keeps track of the Current Target to move towards
        private Transform currentTarget;

        void Start()
        {
            currentTarget = finishingPoint.transform;
        }

        void FixedUpdate()
        {
            transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, currentTarget.position) < 0.1f)
            {
                // Switching Directions
                if (currentTarget == finishingPoint)
                {
                    currentTarget = startingPoint;
                }
                else
                {
                    currentTarget = finishingPoint;
                }
            }
        }


        // Allows the Player to stay on the Platform

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                other.transform.parent = transform;
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                other.transform.parent = null;
            }
        }
    }
}