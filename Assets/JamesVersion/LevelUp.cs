using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.Timeline;
namespace JamesMLAgents
{
    public class LevelUp : MonoBehaviour
    {
        public int startLevel = 1;
        public int currentLevel;
        public PlayerAttack playerAttack;
        public Health health;
        public double currentXP;
        public double startRequiredXP = 10.0;
        public double requiredXP;
        public double leftoverXP;

        public List<double> xpPerLevel;

        public Button Attack_Button;
        public Button Range_Button;
        public Button Health_Button;
        public GameObject levelUpPopup;
        public PlayerAgent playerAgent;
        private float originalTimeScale = 1.0f;

        void Start()
        {
            currentLevel = startLevel;

            xpPerLevel = new List<double>
        {
            10.0,
            15.0,
            25.0,
            40.0,
            55.0,
            75.0,
            100.0
        };

            requiredXP = xpPerLevel[0];
            Attack_Button.onClick.AddListener(() => OnPowerUpChoice("Attack Boost"));
            Range_Button.onClick.AddListener(() => OnPowerUpChoice("Range Boost"));
            Health_Button.onClick.AddListener(() => OnPowerUpChoice("Health Boost"));

            levelUpPopup.SetActive(false);
        }

        public void gainXP(double XPAmount)
        {
            currentXP += XPAmount;
            Debug.Log("Gaining XP! Current XP Amount: " + XPAmount);
            while (currentLevel < xpPerLevel.Count && currentXP >= requiredXP)
            {
                leftoverXP = currentXP - requiredXP;
                Debug.Log("Levelling up!");
                levelUp();
                currentXP = leftoverXP;

                if (currentLevel < xpPerLevel.Count)
                {
                    requiredXP = xpPerLevel[currentLevel];
                }
                else
                {
                    Debug.Log("Max level reached!");
                    requiredXP = double.MaxValue;
                    break;
                }
            }
        }

        public void levelUp()
        {
            currentLevel += 1;
            Debug.Log("Level Up! New Level: " + currentLevel);
            SetActiveRecursively(levelUpPopup, true);
            // Debug.Log("Setting true!");
            originalTimeScale = Time.timeScale;
            Time.timeScale = 0.1f;

            if (playerAgent != null)
            {
                playerAgent.StartPowerUpChoice();
            }
        }

        public void OnPowerUpChoice(string choice)
        {
            Debug.Log("Player chose: " + choice);

            if (choice == "Attack Boost")
            {
                playerAttack.attackDamage += 5f;
                Debug.Log("Granted Attack Boost! Now: " + playerAttack.attackDamage);
            }
            else if (choice == "Range Boost")
            {
                playerAttack.attackRange += 0.25f;
                Debug.Log("Granted Range Boost! Now: " + playerAttack.attackRange);
            }
            else if (choice == "Health Boost")
            {
                health.maxHealth += 5f;
                health.currentHealth += 5f;

                Debug.Log("Granted Health Boost! Now: " + health.maxHealth);
                RectTransform barTransform = health.healthbarFill.GetComponent<RectTransform>();
                Vector2 size = barTransform.sizeDelta;
                size.x += 0.6f;
                barTransform.sizeDelta = size;
                health.UpdateHealthBar();

            }
            playerAgent.HandlePickPowerup();
            levelUpPopup.SetActive(false);

            //Debug.Log("Setting False!");
            Time.timeScale = originalTimeScale;
        }
        public void ApplyPowerUpChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    OnPowerUpChoice("Attack Boost");
                    break;
                case 2:
                    OnPowerUpChoice("Range Boost");
                    break;
                case 3:
                    OnPowerUpChoice("Health Boost");
                    break;
                default:
                    Debug.Log("Invalid powerup choice: " + choice);
                    break;
            }
            Debug.Log("Apply PowerUpChoice!");
        }
        public void SetActiveRecursively(GameObject obj, bool state)
        {
            obj.SetActive(state);
            foreach (Transform child in obj.transform)
            {
                SetActiveRecursively(child.gameObject, state);
            }
        }
        public void ResetLevel()
        {
            currentLevel = 1;
            currentXP = 1;
            requiredXP = xpPerLevel[0];
            leftoverXP = 0;
        }
    }
}