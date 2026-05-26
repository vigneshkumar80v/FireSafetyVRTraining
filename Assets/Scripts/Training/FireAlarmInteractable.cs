using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class FireAlarmInteractable : MonoBehaviour
{
    private bool activated = false;
    public AudioSource alarmAudio;
    private Renderer alarmRenderer;

    void Awake()
    {
        alarmRenderer = GetComponent<Renderer>();

        if (GetComponent<Collider>() == null)
            gameObject.AddComponent<BoxCollider>();

        var interactable = gameObject.AddComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(_ => ActivateAlarm());
    }

    void ActivateAlarm()
    {
        if (activated) return;
        activated = true;
        if (alarmAudio) alarmAudio.Play();
        EventBus.Raise(new AlarmActivatedEvent());
        StartCoroutine(FlashAlarm());
        Debug.Log("Alarm Activated!");
    }

    IEnumerator FlashAlarm()
    {
        while (true)
        {
            alarmRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.3f);
            alarmRenderer.material.color = Color.white;
            yield return new WaitForSeconds(0.3f);
        }
    }

    public void StopAlarm()
{
    StopAllCoroutines();
    if (alarmAudio) alarmAudio.Stop();
    if (alarmRenderer) alarmRenderer.material.color = Color.grey;
    Debug.Log(" Alarm Stopped!");
}

}