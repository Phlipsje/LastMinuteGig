using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the MainMenu scene once the intro animation has finished.
/// </summary>
public class IntroductionScreen : MonoBehaviour
{
    [SerializeField] private AnimatorStateObserver animatorStateObserver;

    protected void Awake()
    {
        animatorStateObserver.AnimatorStateEnteredEvent += OnAnimatorStateEnteredEvent;
    }

    private void OnAnimatorStateEnteredEvent(string stateTag)
    {
        if (stateTag == "IdleOut")
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
