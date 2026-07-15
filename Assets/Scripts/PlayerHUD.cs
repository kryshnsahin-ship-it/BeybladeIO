using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public PlayerProgression progression;
    public BoostSystem boostSystem;

    public Slider growthSlider;
    public TMP_Text growthText;

    public Slider boostSlider;
    public TMP_Text boostText;

    void Update()
    {
        if (progression != null)
        {
            float required = progression.XPRequiredForNextLevel();
            float progress01 = required > 0f ? progression.currentXP / required : 0f;

            if (growthSlider != null) growthSlider.value = progress01;
            if (growthText != null) growthText.text = $"{progression.currentSides} köþe ({progress01 * 100f:F0}%)";
        }

        if (boostSystem != null)
        {
            float boostProgress01 = boostSystem.CurrentEnergy / boostSystem.maxEnergy;
            if (boostSlider != null) boostSlider.value = boostProgress01;

            if (boostText != null)
            {
                if (boostSystem.IsBoosting)
                {
                    boostText.text = "BOOST!";
                    boostText.color = Color.yellow;
                }
                else if (boostSystem.IsFull)
                {
                    boostText.text = "HAZIR";
                    boostText.color = Color.cyan;
                }
                else
                {
                    boostText.text = $"%{boostProgress01 * 100f:F0}";
                    boostText.color = Color.white;
                }
            }
        }
    }
}