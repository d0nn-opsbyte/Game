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
