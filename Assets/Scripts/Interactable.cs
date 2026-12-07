using UnityEngine;

public class Interactable : MonoBehaviour
{

    public virtual void OnEnterInteractionZone()
    {
        Debug.Log("Enter interaction zone");
    }

    public virtual void OnExitInteractionZone()
    {
        Debug.Log("Exit interaction zone");
    }
}
