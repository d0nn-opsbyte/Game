#!/bin/bash
# Kenyan Bus Simulator Project Setup Script

echo "🚌 Setting up Kenyan Bus Simulator project..."
echo "=============================================="

# Create Unity project structure
echo "Creating directory structure..."
mkdir -p Assets/{Scripts/{Core,Vehicles,AI,UI,World,Managers},Scenes,Models,Textures,Audio,Prefabs,Materials,UI,Shaders,Plugins}
mkdir -p Assets/Resources/{Maps,Vehicles,Characters,Data}
mkdir -p ProjectSettings Packages

# Create core C# scripts
echo "Creating core C# scripts..."

# GameManager
cat > Assets/Scripts/Core/GameManager.cs << 'EOL'
using UnityEngine;

namespace KenyanBusSimulator.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        
        [Header("Game Settings")]
        public bool useKenyanTrafficRules = true;
        public float gameTimeScale = 1.0f;
        
        [Header("Player Progress")]
        public int playerMoney = 5000;
        public int playerReputation = 50;
        public int completedRoutes = 0;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        public void AddMoney(int amount)
        {
            playerMoney += amount;
            Debug.Log($"Earned {amount} KES. Total: {playerMoney} KES");
        }
    }
}
EOL

# MatatuController
cat > Assets/Scripts/Vehicles/MatatuController.cs << 'EOL'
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
EOL

# Create placeholder files for other directories
touch Assets/Scenes/MainScene.unity
touch Assets/Models/.gitkeep
touch Assets/Textures/.gitkeep
touch Assets/Audio/.gitkeep
touch Assets/Prefabs/.gitkeep
touch Assets/Materials/.gitkeep
touch Assets/UI/.gitkeep

echo "✅ Project structure created!"
echo ""
echo "🎯 NEXT STEPS:"
echo "1. Open Unity Hub"
echo "2. Create NEW PROJECT in this directory: $(pwd)"
echo "3. Choose '3D Core' template"
echo "4. Wait for Unity to initialize"
echo "5. Your scripts will be ready in the Assets folder!"
echo ""
echo "📁 Project structure created:"
find . -type d -name "Scripts" -o -name "Scenes" -o -name "Models" | head -10


