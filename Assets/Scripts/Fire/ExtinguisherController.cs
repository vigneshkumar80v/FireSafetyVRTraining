using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;

public class ExtinguisherController : MonoBehaviour
{
    [Header("Spray Settings")]
    public ParticleSystem sprayParticles;
    public float sprayRange = 3f;
    public LayerMask fireLayer;

    private bool isGrabbed = false;
    private bool isSpraying = false;
    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(_ => OnGrabbed());
        grabInteractable.selectExited.AddListener(_ => OnReleased());
    }

    void OnGrabbed()
    {
        isGrabbed = true;
        EventBus.Raise(new TaskCompletedEvent { taskName = "GrabExtinguisher" });
        Debug.Log("Extinguisher Grabbed!");
    }

    void OnReleased()
    {
        isGrabbed = false;
        StopSpray();
        Debug.Log("Extinguisher Released!");
    }

    void Update()
    {
        if (!isGrabbed) return;

        // Works for both XR Device Simulator AND real Quest controllers
        bool triggerPressed = false;

       // Method 1 — Real XR controller
var devices = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
UnityEngine.XR.InputDevices.GetDevicesAtXRNode(
    UnityEngine.XR.XRNode.RightHand, devices);

if (devices.Count > 0)
{
    devices[0].TryGetFeatureValue(
        UnityEngine.XR.CommonUsages.triggerButton, out triggerPressed);
}

        
if (UnityEngine.InputSystem.Keyboard.current != null &&
    UnityEngine.InputSystem.Keyboard.current.spaceKey.isPressed)
    triggerPressed = true;

if (UnityEngine.InputSystem.Mouse.current != null &&
    UnityEngine.InputSystem.Mouse.current.leftButton.isPressed)
    triggerPressed = true;

        if (triggerPressed) StartSpray();
        else StopSpray();

        if (isSpraying) CheckFireHit();
    }

    void StartSpray()
    {
        if (isSpraying) return;
        isSpraying = true;
        if (sprayParticles) sprayParticles.Play();
        Debug.Log("Spraying!");
    }

    void StopSpray()
    {
        if (!isSpraying) return;
        isSpraying = false;
        if (sprayParticles) sprayParticles.Stop();
    }

    void CheckFireHit()
    {
        
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(transform.position, transform.forward * sprayRange, Color.cyan);

        if (Physics.Raycast(ray, out RaycastHit hit, sprayRange, fireLayer))
        {
            Debug.Log($"Spray hitting: {hit.collider.name}");
            var fire = hit.collider.GetComponent<FireController>();
            fire?.ApplyExtinguisher(Time.deltaTime);
        }
    }
}