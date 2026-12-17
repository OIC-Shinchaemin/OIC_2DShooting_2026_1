using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private float blinkingInterval = 0.5f;

    private bool isStarting;
    private bool isEnterTextVisible = true;
    private GUIStyle titleStyle;
    private GUIStyle enterStyle;

    private void Start()
    {
        StartCoroutine(BlinkingCoroutine());
    }

    private void Update()
    {
        if (isStarting || !Input.GetKeyDown(KeyCode.Return))
        {
            return;
        }

        isStarting = true;
        if (FadeController.Instance != null)
        {
            FadeController.Instance.FadeOut(1.5f, LoadGameScene);
        }
        else
        {
            LoadGameScene();
        }
    }

    private void OnGUI()
    {
        GUI.depth = 0;
        GUI.color = new Color(0.38f, 0.73f, 1f, 1f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.fontSize = Mathf.Max(36, Screen.height / 16);
            titleStyle.normal.textColor = new Color(1f, 0.81f, 0f, 1f);

            enterStyle = new GUIStyle(GUI.skin.label);
            enterStyle.alignment = TextAnchor.MiddleCenter;
            enterStyle.fontStyle = FontStyle.Bold;
            enterStyle.fontSize = Mathf.Max(28, Screen.height / 23);
            enterStyle.normal.textColor = Color.cyan;
        }

        GUI.Label(new Rect(0f, Screen.height * 0.34f, Screen.width, Screen.height * 0.12f),
            "2D Shooting Game", titleStyle);

        if (isEnterTextVisible)
        {
            GUI.Label(new Rect(0f, Screen.height * 0.62f, Screen.width, Screen.height * 0.1f),
                "Push Enter Key", enterStyle);
        }
    }

    private IEnumerator BlinkingCoroutine()
    {
        while (!isStarting)
        {
            yield return new WaitForSeconds(blinkingInterval);
            isEnterTextVisible = !isEnterTextVisible;
        }
    }

    private void LoadGameScene()
    {
        SceneManager.LoadScene("01_GameScene");
    }
}
