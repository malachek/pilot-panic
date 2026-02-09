using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using UnityEngine.SceneManagement;
using FMOD.Studio;


public class AudioManager : MonoBehaviour
{ 
    //Not using volume menu in this demo

    //[Header("Volume")]
    //[Range(0, 1)]

    //public float masterVolume = 1;
    //[Range(0, 1)]

    //public float musicVolume = 1;
    //[Range(0, 1)]

    //public float ambianceVolume = 1;
    //[Range(0, 1)]

    //public float SFXVolume = 1;

    //private Bus masterBus;

    //private Bus musicBus;

    //private Bus ambianceBus;

    //private Bus sfxBus;


    private List<EventInstance> eventInstances;

    private List<StudioEventEmitter> eventEmitters;

    private EventInstance MusicEventInstance;
    public static AudioManager instance {get; private set;}



   
   private void Start()
   {
        // Check if the instance exists before trying to use it
        if (FMODEvents.instance != null)
        {
            InitializeMusic(FMODEvents.instance.GameMusic);
            Debug.Log("Successfully initialized Music");
        }
        else
        {
            Debug.LogError("FMODEvents instance was null during AudioManager Start!");
        }
    }

  
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Prototype")
        {
            InitializeMusic(FMODEvents.instance.GameMusic);
            Debug.Log("Trying to start BG MUSIC");
        }
    }


    private void Awake()
    {
        if(instance != null)
        {
            Debug.LogError ("Found more than one Audio Manager in the scene");
        }
        instance = this;
        eventInstances = new List<EventInstance>();
        eventEmitters = new List<StudioEventEmitter>();

        //masterBus = RuntimeManager.GetBus("bus:/");
        //musicBus = RuntimeManager.GetBus("bus:/Music");
        //ambianceBus = RuntimeManager.GetBus("bus:/Ambiance");
        //sfxBus = RuntimeManager.GetBus("bus:/SFX");
    }

    
    private void Update()
    {
        {
            //masterBus.setVolume(masterVolume);
            //musicBus.setVolume(musicVolume);
            //ambianceBus.setVolume(ambianceVolume);
            //sfxBus.setVolume(SFXVolume);
        }
    }

    private void InitializeMusic(EventReference MusicEventReference )
    {
        MusicEventInstance = CreateInstance(MusicEventReference);
        MusicEventInstance.start();
    }


    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public EventInstance CreateInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstances.Add(eventInstance);
        return eventInstance;
    }

    public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
    {
        StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
        emitter.EventReference = eventReference;
        eventEmitters.Add(emitter);
        return emitter;
    }

    private void CleanUp()
    {
        foreach (EventInstance eventInstance in eventInstances)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            eventInstance.release();
        }
        //stop all the event emitters, bc if not, it could hang around for future scene changes
        foreach (StudioEventEmitter emitter in eventEmitters)
        {
            emitter.Stop();
        }
    }

    private void OnDestroy()
    {
        CleanUp();
    }
    


}
