using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommunityTypingUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private Button postButton;
    [SerializeField] private GameObject RecommendObject;
    [SerializeField] private GameObject arrow;
    [SerializeField] private GameObject replyObject1;
    [SerializeField] private GameObject replyObject2;
    [SerializeField] private GameObject keyEmphasizer;

    [SerializeField] private TMP_Text recommendText;
    [SerializeField] private int targetRecommend = 128;

    [SerializeField] private string title;
    [TextArea(4, 10)]
    [SerializeField] private string content;

    private int currentRecommend;
    private int currentIndex;
    private bool isTypingTitle;
    private bool isTypingContent;

    void OnEnable()
    {
        Initialize();
        postButton.onClick.AddListener(Post);
    }

    public void Initialize()
    {
        titleText.text = "";
        contentText.text = "";

        currentIndex = 0;
        isTypingTitle = true;
        isTypingContent = false;
    }

    private void Update()
    {
        if (Input.anyKeyDown && !Input.GetMouseButtonDown(0))
        {
            TypeNextCharacter();
        }
    }

    private void TypeNextCharacter()
    {
        if (isTypingTitle)
        {
            titleText.text += title[currentIndex];
            currentIndex++;
            AudioManager.Instance.PlayType();

            if (currentIndex >= title.Length)
            {
                isTypingTitle = false;
                isTypingContent = true;
                currentIndex = 0;
            }
            keyEmphasizer.SetActive(false);
        }
        else if (isTypingContent)
        {
            contentText.text += content[currentIndex];
            currentIndex++;
            AudioManager.Instance.PlayType();

            if (currentIndex >= content.Length)
            {
                isTypingContent = false;
                arrow.SetActive(true);
            }
        }
    }

    private void Post()
    {
        if (!isTypingTitle && !isTypingContent)
        {
            arrow.SetActive(false);
            postButton.gameObject.SetActive(false);
            RecommendObject.SetActive(true);
            StartCoroutine(RaiseRecommend());
        }
    }

    private IEnumerator RaiseRecommend()
    {
        currentRecommend = 0;
        recommendText.text = currentRecommend.ToString();

        while (currentRecommend < targetRecommend)
        {
            currentRecommend++;

            recommendText.text = currentRecommend.ToString();

            float delay = Mathf.Lerp(0.01f, 0.05f, (float)currentRecommend / targetRecommend);

            yield return new WaitForSeconds(delay);
        }

        yield return new WaitForSeconds(0.5f);
        replyObject1.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        replyObject2.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        PrologueManager.Instance.OnEmail();
    }
}