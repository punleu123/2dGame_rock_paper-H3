using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    private Animator animator;
    private Button button;

    void Start()
    {
        animator = GetComponent<Animator>();
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    void OnButtonClicked()
    {
        Debug.Log(gameObject.name + " clicked");
        StartCoroutine(PlayScaleAnimation());
    }

    IEnumerator PlayScaleAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("isClicked", true);
            yield return new WaitForSeconds(0.5f); // Duration of scale animation
            animator.SetBool("isClicked", false);
        }
    }
}
