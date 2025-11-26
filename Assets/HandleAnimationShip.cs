using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HandleAnimationShip : MonoBehaviour
{
    public Animator shipAnimator;
    public float delayAfterAnimation = 5f;
    //public Image blackScreenImage;
    //public float fadeDuration = 2f;

    void Start()
    {
        shipAnimator = GetComponent<Animator>();
        shipAnimator.SetTrigger("triggerEntry");
        StartCoroutine(WaitForAnimationThenNextScene());
    }

    IEnumerator WaitForAnimationThenNextScene()
    {
        AnimatorClipInfo[] clipInfo = shipAnimator.GetCurrentAnimatorClipInfo(0);
        float animationDuration = clipInfo.Length > 0 ? clipInfo[0].clip.length : 0f;

        yield return new WaitForSeconds(animationDuration + delayAfterAnimation);

        //yield return StartCoroutine(FadeToBlack());

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    //IEnumerator FadeToBlack()
    //{
    //    if (blackScreenImage == null)
    //        yield break;

    //    Color color = blackScreenImage.color;
    //    float elapsed = 0f;

    //    while (elapsed < fadeDuration)
    //    {
    //        elapsed += Time.deltaTime;
    //        float alpha = Mathf.Clamp01(elapsed / fadeDuration);
    //        color.a = alpha;
    //        blackScreenImage.color = color;
    //        yield return null;
    //    }

    //    color.a = 1f;
    //    blackScreenImage.color = color;
    //}
}
