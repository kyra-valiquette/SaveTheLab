using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class RestoreIntroOutroHud
{
    [InitializeOnLoadMethod]
    private static void RestoreMissingScreens()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode
                || SceneManager.GetActiveScene().path != "Assets/Scenes/STL_N01.unity")
                return;

            GameObject hud = GameObject.Find("HUD");
            if (hud != null && hud.transform.Find("IntroPanel") == null)
                Restore();
        };
    }

    [MenuItem("Tools/SaveTheLab/Restore Intro and Outro HUD")]
    private static void Restore()
    {
        GameObject hud = GameObject.Find("HUD");
        Interface3D interfaceJeu = hud != null ? hud.GetComponent<Interface3D>() : null;
        if (hud == null || interfaceJeu == null || hud.GetComponent<Canvas>() == null)
        {
            Debug.LogError("HUD canvas with Interface3D was not found.");
            return;
        }

        TMP_FontAsset font = hud.GetComponentInChildren<TextMeshProUGUI>(true).font;
        GameObject intro = CreateScreen(hud.transform, "IntroPanel",
            "SAVE THE LAB // SYSTEM INTERFACE",
            "SAVE THE LAB",
            "Recover the power cells and reach the exit.\nWatch out for Catherine.",
            "PLAY",
            font);
        GameObject outro = CreateScreen(hud.transform, "OutroPanel",
            "MISSION STATUS // COMPLETE",
            "MISSION COMPLETE",
            "The lab is secure.\nTry again?",
            "TRY AGAIN",
            font);

        outro.SetActive(false);
        intro.SetActive(true);
        intro.transform.SetAsLastSibling();
        outro.transform.SetAsLastSibling();

        SerializedObject serializedInterface = new SerializedObject(interfaceJeu);
        serializedInterface.FindProperty("introPanel").objectReferenceValue = intro;
        serializedInterface.FindProperty("outroPanel").objectReferenceValue = outro;
        serializedInterface.FindProperty("playButton").objectReferenceValue =
            intro.transform.Find("Card/PlayButton").GetComponent<Button>();
        serializedInterface.FindProperty("tryAgainButton").objectReferenceValue =
            outro.transform.Find("Card/PlayButton").GetComponent<Button>();
        serializedInterface.ApplyModifiedProperties();

        Scene scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            Debug.LogError("The scene could not be saved.");
    }

    private static GameObject CreateScreen(
        Transform parent,
        string name,
        string overline,
        string title,
        string description,
        string buttonLabel,
        TMP_FontAsset font)
    {
        Transform existing = parent.Find(name);
        if (existing != null)
            Undo.DestroyObjectImmediate(existing.gameObject);

        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(panel, $"Create {name}");
        panel.transform.SetParent(parent, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.005f, 0.015f, 0.025f, 0.92f);

        GameObject card = CreateRect("Card", panel.transform, new Vector2(680f, 430f));
        Image cardImage = card.AddComponent<Image>();
        cardImage.color = new Color(0.008f, 0.075f, 0.09f, 0.98f);

        CreateLabel("Overline", card.transform, overline, 16f,
            new Vector2(0f, 145f), new Vector2(580f, 32f),
            new Color(0.15f, 0.82f, 0.9f, 1f), font);
        CreateLabel("Title", card.transform, title, 42f,
            new Vector2(0f, 80f), new Vector2(600f, 64f), Color.white, font);
        CreateLabel("Description", card.transform, description, 20f,
            new Vector2(0f, 0f), new Vector2(580f, 80f),
            new Color(0.78f, 0.87f, 0.9f, 1f), font);

        GameObject buttonObject = new GameObject(
            "PlayButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(buttonObject, $"Create {buttonLabel} button");
        buttonObject.transform.SetParent(card.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, -112f);
        buttonRect.sizeDelta = new Vector2(260f, 60f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.02f, 0.68f, 0.82f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;

        CreateLabel("Label", buttonObject.transform, buttonLabel, 22f,
            Vector2.zero, new Vector2(250f, 54f), Color.white, font);
        return panel;
    }

    private static GameObject CreateRect(string name, Transform parent, Vector2 size)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(gameObject, $"Create {name}");
        gameObject.transform.SetParent(parent, false);
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        return gameObject;
    }

    private static void CreateLabel(
        string name,
        Transform parent,
        string text,
        float fontSize,
        Vector2 position,
        Vector2 size,
        Color color,
        TMP_FontAsset font)
    {
        GameObject label = CreateRect(name, parent, size);
        TextMeshProUGUI textComponent = label.AddComponent<TextMeshProUGUI>();
        textComponent.text = text;
        textComponent.fontSize = fontSize;
        textComponent.font = font;
        textComponent.color = color;
        textComponent.alignment = TextAlignmentOptions.Center;
        textComponent.raycastTarget = false;
        label.GetComponent<RectTransform>().anchoredPosition = position;
    }
}
