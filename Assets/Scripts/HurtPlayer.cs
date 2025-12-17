using UnityEngine;

public class HurtPlayer : MonoBehaviour
{
    public float damageInflicted = 5f;

    public AudioSource soundAfterHurts;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player")) {
            Debug.Log("hurt player triggered");
            collision.gameObject.GetComponent<Health>().TakeDamage(damageInflicted, transform.position);

            if (soundAfterHurts != null)
            {
                soundAfterHurts.Play();
            }
        }
    }
}