using System.Collections.Generic;
using UnityEngine;
namespace JamesMLAgents
{
    public class PickupManager : MonoBehaviour
    {
        public List<XP> activeXP = new List<XP>();
        public List<HealthPickup> activeHealthPickup = new List<HealthPickup>();

        public void RegisterXP(XP xp)
        {
            activeXP.Add(xp);
        }

        public void UnregisterXP(XP xp)
        {
            activeXP.Remove(xp);
        }

        public void ClearXP()
        {
            foreach (XP xp in activeXP)
            {
                if (xp != null)
                    Destroy(xp.gameObject);
            }
            activeXP.Clear();
        }


        public void RegisterHealthPickup(HealthPickup healthPickup)
        {
            activeHealthPickup.Add(healthPickup);
        }

        public void UnregisterHealthPickup(HealthPickup healthPickup)
        {
            activeHealthPickup.Remove(healthPickup);
        }

        public void ClearHealthPickup()
        {
            foreach (HealthPickup healthPickup in activeHealthPickup)
            {
                if (healthPickup != null)
                    Destroy(healthPickup.gameObject);
            }
            activeHealthPickup.Clear();
        }
        public void ResetPickups()
        {
            foreach (HealthPickup healthPickup in activeHealthPickup)
            {
                if (healthPickup != null)
                    Destroy(healthPickup.gameObject);
            }
            activeHealthPickup.Clear();

            foreach (XP xp in activeXP)
            {
                if (xp != null)
                    Destroy(xp.gameObject);
            }
            activeXP.Clear();
        }
    }
}