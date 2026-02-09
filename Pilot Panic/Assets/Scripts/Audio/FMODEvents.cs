using System.Collections;
using System.Collections. Generic;
using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{

    [field: Header("Chip Bag")]
    [field: SerializeField] public EventReference ChipBag {get; private set;}

    [field: Header("GameMusic")]
    [field: SerializeField] public EventReference GameMusic { get; private set; }

    [field: Header("NPC Grunts")]
    [field: SerializeField] public EventReference Grunts { get; private set; }

    [field: Header("Task Finished")]
    [field: SerializeField] public EventReference TaskDone { get; private set; }

    [field: Header("Game Win")]
    [field: SerializeField] public EventReference GameWin { get; private set; }

    [field: Header("Game Lose")]
    [field: SerializeField] public EventReference GameLose { get; private set; }

    [field: Header("ALARM")]
    [field: SerializeField] public EventReference ALARM { get; private set; }

    [field: Header("Player Footsteps")]
    [field: SerializeField] public EventReference PlayerFootsteps { get; private set; }



    //Example for future one shot referrences
    //AudioManager.instance.PlayOneShot(FMODEvents.instance.ChipBag, this.transform.position);

    //This can also be used for things without positions: "FMODUnity.RuntimeManager.PlayOneShot("event:/GAMEOVER");"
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
