using System.Collections;
using System.Collections. Generic;
using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{

    [field: Header("Chip Bag")]
    [field: SerializeField] public EventReference ChipBag {get; private set;}

    [field: Header("backgroundMusic")]
    [field: SerializeField] public EventReference backgroundMusic {get; private set;}

    

    //Example for future one shot referrences
    //AudioManager.instance.PlayOneShot(FMODEvents.instance.ChipBag, this.transform.position);
    public static FMODEvents instance {get; private set;}

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one FMOD Events scripts in the scene");
        }
        instance = this;
    }
}
