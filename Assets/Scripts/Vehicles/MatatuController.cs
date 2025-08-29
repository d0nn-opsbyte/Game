using UnityEngine;

namespace KenyanBusSimulator.Vehicles
{
    public class MatatuController : MonoBehaviour
    {
        [Header("Matatu Settings")]
        public string matatuName = "Nissan Matatu";
        public int maxPassengers = 14;
        public int currentPassengers = 0;
        public float baseFare = 50f;
        
        [Header("Physics Settings")]
        public float enginePower = 150f;
        public float brakePower = 100f;
        public float maxSpeed = 120f;
        
        private Rigidbody rb;
        
        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            SetupMatatuPhysics();
        }
        
        private void SetupMatatuPhysics()
        {
            rb.centerOfMass = new Vector3(0, -0.5f, 0);
            rb.mass = 2000f;
        }
        
        public bool AddPassenger()
        {
            if (currentPassengers < maxPassengers)
            {
                currentPassengers++;
                return true;
            }
            return false;
        }
    }
}
