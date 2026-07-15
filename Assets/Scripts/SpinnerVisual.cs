using UnityEngine;

public class SpinnerVisual : MonoBehaviour
{
    public float spinSpeed = 540f; // saniyede kaç derece dönsün

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }
}