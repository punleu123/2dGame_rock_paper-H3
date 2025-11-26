using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    private Animator animator;
    private Button button;
    private GameController gameController;

    void Start()
    {
        animator = GetComponent<Animator>();
        button = GetComponent<Button>();
        gameController = FindObjectOfType<GameController>();
        
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    void OnButtonClicked()
    {
        Debug.Log(gameObject.name + " clicked!");
        StartCoroutine(PlayScaleAnimation());
        
        // Call GameController's OnButtonClick method
        if (gameController != null)
        {
            gameController.OnButtonClick(gameObject);
        }
    }

    IEnumerator PlayScaleAnimation()
    {
        // Trigger Pressed state (scale animation)
        animator.SetTrigger("Pressed");
        
        // Wait for scale animation to finish (0.5 seconds)
        yield return new WaitForSeconds(0.5f);
        
        // Trigger Normal state (back to rotation)
        animator.SetTrigger("Normal");
    }
}