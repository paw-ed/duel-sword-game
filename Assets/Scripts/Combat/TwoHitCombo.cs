using UnityEngine;

public class TwoHitCombo : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Collider weaponCollider;

    [Header("Animator Settings")]
    public string combatLayerName = "Combat";
    public string attack1Trigger = "Attack1";
    public string attack2Trigger = "Attack2";
    public string attackTag = "Attack";       // Animator state’lerine Attack tag’i koy

    [Header("Combo Settings")]
    public float inputBufferTime = 0.18f;

    int combatLayerIndex;
    bool canComboWindow = false;
    bool queuedCombo = false;
    float lastInputTime = -99f;

    public AudioSource audioSource;
    public AudioClip attackAudioClip;
    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        combatLayerIndex = animator.GetLayerIndex(combatLayerName);
        if (weaponCollider != null) weaponCollider.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!IsAttacking())
            {
                // Ýlk saldýrý tetikleniyor
                TriggerAttack(attack1Trigger);
            }
            else
            {
                // Saldýrý esnasýnda combo window varsa queuele
                if (canComboWindow)
                    queuedCombo = true;
                else
                    lastInputTime = Time.time; // input buffer kaydet
            }
        }
    }

    bool IsAttacking()
    {
        // Hit veya baþka animasyonlar tag’i "Hit" olsa bile input block etmeyecek
        var st = animator.GetCurrentAnimatorStateInfo(combatLayerIndex);
        return st.IsTag(attackTag); // sadece Attack tag’li state’lerde true
    }

    void TriggerAttack(string triggerName)
    {
        if (animator != null)
            animator.SetTrigger(triggerName);
        audioSource.PlayOneShot(attackAudioClip); 
    }

    // Animasyon eventleri (isimler birebir)
    public void EnableWeaponHitbox() { if (weaponCollider != null) weaponCollider.enabled = true; }
    public void DisableWeaponHitbox() { if (weaponCollider != null) weaponCollider.enabled = false; }

    public void OpenComboWindow()
    {
        canComboWindow = true;

        if (Time.time - lastInputTime <= inputBufferTime)
            queuedCombo = true;
    }

    public void CloseComboWindow()
    {
        canComboWindow = false;

        if (queuedCombo)
        {
            TriggerAttack(attack2Trigger);
            queuedCombo = false;
        }
    }

    public void OnAttackAnimEnd()
    {
        queuedCombo = false;
        canComboWindow = false;
    }
}
