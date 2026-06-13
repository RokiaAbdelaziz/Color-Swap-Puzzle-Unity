using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening; 

public class WinPanelUI : MonoBehaviour
{
    public RectTransform panelRect; // Draging the WinPanel here
    public Button nextLevelButton;  // Draging the NextLevelButton here

    [Header("Level Settings")]
    public string nextLevelName;    // next level specification

    private void Awake()
    {
        // start completely hidden by moving the panel offscreen below the phone visible layout
        panelRect.anchoredPosition = new Vector2(0, -1500f);

        // listen for the player clicking the button
        nextLevelButton.onClick.AddListener(OnNextLevelClicked);
    }

    // when the level is won
    public void AnimateIn()
    {
        // smoothly slide the panel up from Y: -1500 to Y: 0 (the center of the screen) (also using dotween)
        panelRect.DOAnchorPos(Vector2.zero, 0.5f)
            .SetEase(Ease.OutBack); // for a subtle,overshoot bounce effect
    }

    private void OnNextLevelClicked()
    {
        // Load the next scene
        if (!string.IsNullOrEmpty(nextLevelName))
        {
            SceneManager.LoadScene(nextLevelName);
        }
    }
}