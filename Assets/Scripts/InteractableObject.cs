using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableObject : InteractableBase
{
    protected override void OnInteract()
    {
        Debug.LogError("You're interacting with this object BOZO");
        promptTMP.text = "I interacted with the object. This leads me to blieve the dev team knows how to use unity";
    }
}