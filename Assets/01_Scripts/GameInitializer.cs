using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    private void Start()
    {
        if (FadeController.Instance != null)
        {
            FadeController.Instance.FadeIn();
        }
    }
}
