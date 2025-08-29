using UnityEngine;
using System.Collections.Generic;

namespace KenyanBusSimulator.World
{
    public class NairobiMapManager : MonoBehaviour
    {
        [Header("Nairobi Districts")]
        public Transform cbdDistrict;
        public Transform westlandsArea;
        public Transform eastlandsArea;
        public Transform kangemiArea;
        public Transform kiberaArea;
        
        [Header("Famous Routes")]
        public List<Route> popularMatatuRoutes = new List<Route>();
        
        [Header("Landmarks")]
        public GameObject[] nairobiLandmarks;
        
        [System.Serializable]
        public class Route
        {
            public string routeName;
            public Transform[] stops;
            public float baseFare;
            public int difficulty;
            public string description;
        }
        
        private void Start()
        {
            InitializeNairobiRoutes();
            SpawnLandmarks();
        }
        
        private void InitializeNairobiRoutes()
        {
            // Add famous Nairobi routes
            popularMatatuRoutes.Add(new Route()
            {
                routeName = "CBD to Westlands",
                baseFare = 100f,
                difficulty = 2,
                description = "Through Waiyaki Way with heavy traffic"
            });
            
            popularMatatuRoutes.Add(new Route()
            {
                routeName = "CBD to Eastleigh",
                baseFare = 80f,
                difficulty = 3,
                description = "Through Jogoo Road, watch for pedestrians"
            });
            
            // Add more routes...
        }
        
        private void SpawnLandmarks()
        {
            // This would instantiate Nairobi landmarks
            // IEBC Building, KICC, Times Tower, etc.
        }
        
        public Route GetRoute(string routeName)
        {
            return popularMatatuRoutes.Find(route => route.routeName == routeName);
        }
        
        public Transform[] GetRouteStops(string routeName)
        {
            Route route = GetRoute(routeName);
            return route != null ? route.stops : null;
        }
    }
}