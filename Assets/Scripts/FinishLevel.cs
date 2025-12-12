using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLevel : MonoBehaviour
{
    public static FinishLevel Instance { get; private set; }
    public int EnemyCount = 11;            // Düþman sayýsý
    public CanvasGroup finishCanvasGroup;  // CanvasGroup referansý
    public Animator animator;              // Animator referansý
    public float fadeDuration = 2f;        // Fade süresi (saniye)

    private bool levelFinished = false;

    public AudioSource audioSource;
    public AudioClip winClip;
    private void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        if (!levelFinished && EnemyCount <= 0)
        {
            levelFinished = true;
            StartCoroutine(FinishSequence());
        }
    }

    public void DeathEnemy()
    {
        EnemyCount--;
    }

    private System.Collections.IEnumerator FinishSequence()
    {
        // Animator parametresini aç
        if (animator != null)
        {
            animator.SetBool("Win", true);
        }

        // Canvas'ý aktif et
        if (finishCanvasGroup != null)
        {
            finishCanvasGroup.gameObject.SetActive(true);

            // Þeffaflýktan opak hale yavaþça getir
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                finishCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
                yield return null;
            }
            finishCanvasGroup.alpha = 1f;
        }

        audioSource.PlayOneShot(winClip);
        // 8 saniye bekle
        yield return new WaitForSeconds(8f);

        // Ana menüye geç
        SceneManager.LoadScene("AnaMenu");
    }
}
