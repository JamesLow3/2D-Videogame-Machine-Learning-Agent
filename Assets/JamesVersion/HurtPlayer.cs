using UnityEngine;
namespace JamesMLAgents
{
    public class HurtPlayer : MonoBehaviour
    {
        public float damageInflicted = 5f;


        private void OnCollisionEnter2D(Collision2D collision)
        {
            Debug.Log("hurt player triggered");
            collision.gameObject.GetComponent<Health>().TakeDamage(damageInflicted, transform.position);
        }
    }
}