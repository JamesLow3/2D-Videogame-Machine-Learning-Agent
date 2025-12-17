using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using SteeringCalcs;
namespace JamesMLAgents
{
    public class HealthPickup : MonoBehaviour
    {
        private Animator anim;
        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private Transform _player;
        private Rigidbody2D _playerRb;
        public PlayerAgent playerAgent;
        public PickupManager pickupManager;
        public float maxSpeed = 4.0f;
        public float accelTime = 0.5f;
        public float maxAccel = 1.0f;
        public float magnetRadius = 2.0f;


        void Start()
        {
            anim = this.gameObject.GetComponent<Animator>();
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();

            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                _player = player.transform;
                _playerRb = player.GetComponent<Rigidbody2D>();
                playerAgent = player.GetComponent<PlayerAgent>();
            }
            PickupManager manager = GameObject.FindFirstObjectByType<PickupManager>();
            if (manager != null)
            {
                manager.RegisterHealthPickup(this);
            }
        }

        private void OnDestroy()
        {
            PickupManager manager = GameObject.FindFirstObjectByType<PickupManager>();
            if (manager != null)
            {
                GameObject player = GameObject.Find("Player");
                if (player != null)
                {
                    playerAgent = player.GetComponent<PlayerAgent>();
                    playerAgent.HandleGetXP();
                }

                manager.UnregisterHealthPickup(this);

            }
        }
        void FixedUpdate()
        {
            Vector2 desiredVel = Vector2.zero;

            if ((transform.position - _player.transform.position).magnitude < magnetRadius)
            {
                // Debug.Log("Imma moving!");
                desiredVel = Steering.SeekDirect(transform.position, _player.transform.position, maxSpeed);

            }
            Vector2 steering = Steering.DesiredVelToForce(desiredVel, _rb, accelTime, maxAccel);
            _rb.AddForce(steering);
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.gameObject.CompareTag("Player"))
            {
                //Debug.Log("COLLIDED!");
                Health healthScript = collider.gameObject.GetComponent<Health>();
                if (healthScript != null)
                {
                    if (healthScript.currentHealth + 5.0f <= healthScript.maxHealth)
                    {
                        healthScript.currentHealth += 5.0f;
                    }
                    else
                    {
                        healthScript.currentHealth = healthScript.maxHealth;
                    }
                    healthScript.UpdateHealthBar();

                }
                Destroy(gameObject);
            }
        }
    }
}