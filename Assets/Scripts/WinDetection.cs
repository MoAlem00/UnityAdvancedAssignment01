using System.Collections;
using UnityEngine;
using TMPro;

public class WinDetection : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [TextArea][SerializeField] private string message;
    [SerializeField] private float displayDuration = 2f;

    private Coroutine hideCoroutine;

    void Start()
    {
        NavCharacter.OnDestinationReached += FinishLine;
        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        NavCharacter.OnDestinationReached -= FinishLine;
    }

    void FinishLine(NavCharacter character)
    {
        if (messageText == null) return;

        messageText.text = $"{character.Profile.agentName} {message}";
        messageText.gameObject.SetActive(true);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }
        hideCoroutine = StartCoroutine(HideTextAfterDelay());
    }

    private IEnumerator HideTextAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        messageText.gameObject.SetActive(false);
        hideCoroutine = null;
    }
}