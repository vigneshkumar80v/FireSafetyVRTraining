using UnityEngine;

public class FireController : MonoBehaviour
{
    [Header("References")]
    public GameObject fireEffect;      // drag your asset store fire prefab here
    public ParticleSystem smokeParticles;

    [Header("Settings")]
    public int fireId = 0;
    public float extinguishThreshold = 3f;

    private bool isActive = false;
    private bool isExtinguished = false;
    private float extinguishProgress = 0f;

    void Start()
    {
        // Hide fire at start
        if (fireEffect) fireEffect.SetActive(false);
        if (smokeParticles) smokeParticles.Stop();

        Invoke(nameof(StartFire), 3f);
    }

    public void StartFire()
    {
        isActive = true;
        if (fireEffect) fireEffect.SetActive(true);
        if (smokeParticles) smokeParticles.Play();
        Debug.Log("Fire Started!");  
        EventBus.Raise(new FireStartedEvent { fireId = fireId });
    }

    public void ApplyExtinguisher(float deltaTime)
    {
        if (!isActive || isExtinguished) return;

        extinguishProgress += deltaTime;

        // Gradually shrink the fire visually
        float t = extinguishProgress / extinguishThreshold;
        float scale = Mathf.Lerp(1f, 0f, t);
        if (fireEffect) fireEffect.transform.localScale = Vector3.one * scale;

        if (extinguishProgress >= extinguishThreshold)
            Extinguish();
    }

   private void Extinguish()
{
    isExtinguished = true;
    isActive = false;
    if (fireEffect) fireEffect.SetActive(false);

    // Stop alarm sound when fire is out
    var alarm = FindFirstObjectByType<FireAlarmInteractable>();
    if (alarm != null) alarm.StopAlarm();

    // Linger smoke
    if (smokeParticles)
    {
        var emission = smokeParticles.emission;
        emission.rateOverTime = 0f;
        Invoke(nameof(StopSmoke), 4f);
    }

    EventBus.Raise(new FireExtinguishedEvent { fireId = fireId });
    Debug.Log("Fire Extinguished!");
}

private void StopSmoke()
{
    if (smokeParticles) smokeParticles.Stop();
    Debug.Log("Smoke cleared!");
}
}