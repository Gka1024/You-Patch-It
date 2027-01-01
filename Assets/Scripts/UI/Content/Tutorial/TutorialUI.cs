using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] private Image tutorialImage;
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private Button skipTutorialButton;

    [Header("Tutorial")]
    [SerializeField] private PrologueData[] tutorialPages;

    private int currentPageIndex;

    private void Awake()
    {
        skipTutorialButton.onClick.AddListener(SkipTutorial);
    }

    private void OnEnable()
    {
        currentPageIndex = 0;
        ShowPage();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        currentPageIndex++;

        if (currentPageIndex >= tutorialPages.Length)
        {
            SkipTutorial();
            return;
        }

        ShowPage();
    }

    private void ShowPage()
    {
        PrologueData page = tutorialPages[currentPageIndex];

        tutorialImage.sprite = page.background;
        tutorialText.text = page.description;
    }

    private void SkipTutorial()
    {
        gameObject.SetActive(false);
    }
}