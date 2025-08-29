using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KenyanBusSimulator.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Main HUD")]
        public TMP_Text moneyText;
        public TMP_Text passengersText;
        public TMP_Text reputationText;
        public TMP_Text currentRouteText;
        
        [Header("Matatu Info")]
        public Slider conditionSlider;
        public Image conditionFillImage;
        
        [Header("Kenyan Elements")]
        public GameObject matatuSloganPanel;
        public TMP_Text matatuSloganText;
        public string[] kenyanSlogans = {
            "Hakuna Matata!", "Tuko Tena!", "God's Time is Best",
            "In God We Trust", "Blessed", "No hurry in life"
        };
        
        private void Update()
        {
            UpdateHUD();
        }
        
        private void UpdateHUD()
        {
            if (GameManager.Instance)
            {
                moneyText.text = $"{GameManager.Instance.playerMoney} KES";
                reputationText.text = $"Rep: {GameManager.Instance.playerReputation}";
            }
        }
        
        public void ShowMatatuSlogan()
        {
            if (kenyanSlogans.Length > 0 && matatuSloganPanel && matatuSloganText)
            {
                string randomSlogan = kenyanSlogans[Random.Range(0, kenyanSlogans.Length)];
                matatuSloganText.text = randomSlogan;
                matatuSloganPanel.SetActive(true);
                
                // Hide after few seconds
                Invoke("HideSlogan", 3f);
            }
        }
        
        private void HideSlogan()
        {
            if (matatuSloganPanel)
            {
                matatuSloganPanel.SetActive(false);
            }
        }
        
        public void UpdatePassengerCount(int current, int max)
        {
            passengersText.text = $"{current}/{max} Passengers";
        }
        
        public void ShowRouteInfo(string routeName, string description)
        {
            currentRouteText.text = $"{routeName}\n<size=70%>{description}</size>";
        }
    }
}