using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public static PlayerInteraction Instance;

    [SerializeField] private LayerMask interactionLayer;

    [SerializeField] private float cleanPower = 5f;

    private SphereCollider _sphere;

    public float CleanPower => cleanPower;

    private void Awake()
    {
        Instance = this;
        _sphere = GetComponent<SphereCollider>();
    }

    public void UpgradeCleanPower(float amount)
    {
        cleanPower += amount;
    }

    public void UpgradeRange(float amount)
    {
        _sphere.radius += amount;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsInteractable(other)) return;

        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;

        interactable.OnEnterInteractionZone();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsInteractable(other)) return;

        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;

        interactable.OnExitInteractionZone();
    }

    private bool IsInteractable(Collider other)
    {
        return (interactionLayer.value & (1 << other.gameObject.layer)) != 0;
    }
}
