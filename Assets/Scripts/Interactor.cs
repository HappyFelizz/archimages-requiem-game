using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public interface IInteractable
{
    void Interact();
}


public class Interactor : MonoBehaviour
{
    public Transform InteractorSource;
    public float InteractRange;
    private GameObject lastInteractedObject;
 

    void Start() { }

    void Update()
    {
        if (InteractorSource == null) return;

        Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
        if (Physics.Raycast(r, out RaycastHit hitInfo, InteractRange))
        {
            if (hitInfo.collider.gameObject.TryGetComponent<IInteractable>(out var interactObj))
            {
                var hitObject = hitInfo.collider.gameObject;

                // Só chama Interact se NÃO for LevelChange
                if (!(interactObj is LevelChange))
                {
                    if (lastInteractedObject != hitObject)
                    {
                        interactObj.Interact();
                        lastInteractedObject = hitObject;
                    }
                }
                return;
            }
        }

        // reset quando não estamos mais mirando no objeto
        lastInteractedObject = null;
    }
}
