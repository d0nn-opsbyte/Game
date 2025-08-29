using UnityEngine;
using System.Collections.Generic;

namespace KenyanBusSimulator.AI
{
    public class KenyanTrafficAI : MonoBehaviour
    {
        [Header("Kenyan Driving Behavior")]
        public float overtakingAggression = 0.8f;
        public float laneDiscipline = 0.3f;
        public float hootingFrequency = 0.6f;
        public float speedVariation = 0.4f;
        
        [Header("Matatu Specific")]
        public bool canOverload = true;
        public bool canStopAnywhere = true;
        public float routeDeviationChance = 0.2f;
        
        private List<Transform> popularStops = new List<Transform>();
        private float lastHootTime;
        
        public void InitializeKenyanBehavior()
        {
            // Load popular matatu stops
            FindPopularStops();
            
            // Set random Kenyan driving style
            overtakingAggression = Random.Range(0.6f, 0.9f);
            hootingFrequency = Random.Range(0.4f, 0.8f);
        }
        
        private void FindPopularStops()
        {
            // This would find actual popular stops in the scene
            GameObject[] stops = GameObject.FindGameObjectsWithTag("BusStop");
            foreach (GameObject stop in stops)
            {
                popularStops.Add(stop.transform);
            }
        }
        
        public Transform GetRandomPopularStop()
        {
            if (popularStops.Count > 0)
            {
                return popularStops[Random.Range(0, popularStops.Count)];
            }
            return null;
        }
        
        public bool ShouldHootNow()
        {
            float chance = Random.Range(0f, 1f);
            return chance < hootingFrequency && Time.time - lastHootTime > 5f;
        }
        
        public bool ShouldOvertake()
        {
            return Random.Range(0f, 1f) < overtakingAggression;
        }
    }
}