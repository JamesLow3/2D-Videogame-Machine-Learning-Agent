using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using SteeringCalcs;
public class XP : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    public PlayerAgent playerAgent;
    public PickupManager pickupManager;
    private Transform _player;
    private Rigidbody2D _playerRb;
    public float maxSpeed = 5.0f;
    public float accelTime = 0.5f;
    public float maxAccel = 1.0f;
    public float magnetRadius = 2.0f;
    public PlayerAgentIzz playerAgentIzz;


    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        playerAgent = FindFirstObjectByType<PlayerAgent>();

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            _player = player.transform;
            _playerRb = player.GetComponent<Rigidbody2D>();
            playerAgent = player.GetComponent<PlayerAgent>();
        }

        pickupManager = GameObject.FindFirstObjectByType<PickupManager>();
        if (pickupManager != null)
        {
            pickupManager.RegisterXP(this);
        }
    }

    /*private void OnDestroy()
    {
        pickupManager = FindFirstObjectByType<PickupManager>();
        if (pickupManager != null)
        {
            GameObject player = GameObject.Find("Player");
            playerAgent = player.GetComponent<PlayerAgent>();
            playerAgent.HandleGetXP();
            pickupManager.UnregisterXP(this);
            
        }

        pickupManager = FindFirstObjectByType<PickupManager>();
        if (pickupManager != null)
        {
            pickupManager.RegisterXP(this);
        }
    }*/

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
            LevelUp levelUpScript = collider.gameObject.GetComponent<LevelUp>();
            if (levelUpScript != null)
            {
                levelUpScript.gainXP(5.0);
            }
            if (pickupManager != null)
            {
                pickupManager.UnregisterXP(this);
            }
            if (playerAgent != null)
            {
                playerAgentIzz.PickupsReward();
            }
            Destroy(gameObject);
        }
    }
}