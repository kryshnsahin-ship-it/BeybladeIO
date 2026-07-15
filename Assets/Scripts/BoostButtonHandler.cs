using UnityEngine;

public class BoostButtonHandler : MonoBehaviour
{
    public BoostSystem boostSystem;

    public void OnBoostButtonPressed()
    {
        if (boostSystem != null)
        {
            boostSystem.TryActivateBoost();
        }
    }
}